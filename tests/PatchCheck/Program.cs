// Checks everything in Spool.dll that the compiler cannot: what Harmony resolves only when the game starts.
// A game update that renames a private field, adds an overload or renames a parameter still compiles, and then
// the patch throws at start-up (and takes the rest of its class with it). This finds those without the game running.
//
//   dotnet run --project tests/PatchCheck -- <Spool.dll> <game Managed dir> [more assembly dirs...]
//
// Checked: every [HarmonyPatch] target exists and is not ambiguous; ___field parameters name real fields;
// parameters that are meant to be the original's arguments have the original's names; __N indexes are in range;
// AccessTools.Method/Field/Property("name") calls with a constant type and name; PlayerData.GetBool("x") style
// calls name real PlayerData fields.
// Not checked (they live in the game's assets, not its code): PlayMaker state and event names, object names,
// tool and item names.
using Mono.Cecil;
using Mono.Cecil.Cil;

if (args.Length < 2)
{
    Console.Error.WriteLine("usage: PatchCheck <mod.dll> <game Managed dir> [more dirs]");
    return 2;
}

var resolver = new DefaultAssemblyResolver();
foreach (var dir in args.Skip(1)) resolver.AddSearchDirectory(dir);
resolver.AddSearchDirectory(Path.GetDirectoryName(Path.GetFullPath(args[0])));
var mod = AssemblyDefinition.ReadAssembly(args[0], new ReaderParameters { AssemblyResolver = resolver });

int problems = 0, patches = 0, lookups = 0;
void Problem(string where, string what)
{
    problems++;
    Console.WriteLine($"PROBLEM {where}: {what}");
}

static TypeDefinition Def(TypeReference t)
{
    try { return t?.Resolve(); } catch { return null; }
}

static IEnumerable<TypeDefinition> SelfAndBases(TypeDefinition t)
{
    for (var c = t; c != null; c = Def(c.BaseType)) yield return c;
}

// typeof(List<int>) in an attribute and the parameter type of the method it means have the same FullName.
static string Name(TypeReference t) => t.FullName.Replace("/", "+");

var special = new HashSet<string> { "__instance", "__result", "__state", "__originalMethod", "__runOriginal", "__args", "__exception", "__resultRef" };
var patchMethodNames = new HashSet<string> { "Prefix", "Postfix", "Transpiler", "Finalizer", "ILManipulator" };
var patchMethodAttrs = new HashSet<string> { "HarmonyPrefix", "HarmonyPostfix", "HarmonyTranspiler", "HarmonyFinalizer", "HarmonyILManipulator" };

// One [HarmonyPatch(...)] attribute, or several merged (class level + method level).
(TypeReference type, string method, string kind, List<TypeReference> argTypes) Merge(IEnumerable<CustomAttribute> attrs)
{
    TypeReference type = null;
    string method = null, kind = "Normal";
    List<TypeReference> argTypes = null;
    foreach (var a in attrs)
    {
        foreach (var arg in a.ConstructorArguments)
        {
            switch (arg.Value)
            {
                case TypeReference tr when type == null && arg.Type.FullName == "System.Type": type = tr; break;
                case TypeReference tr: (argTypes ??= new List<TypeReference>()).Add(tr); break;
                case string s: method = s; break;
                case CustomAttributeArgument[] list when arg.Type.FullName == "System.Type[]":
                    argTypes = list.Select(x => (TypeReference)x.Value).ToList(); break;
                default:
                    if (arg.Type.Name == "MethodType") kind = ((int)arg.Value) switch { 1 => "Getter", 2 => "Setter", 3 => "Constructor", 4 => "StaticConstructor", 5 => "Enumerator", _ => "Normal" };
                    break;
            }
        }
    }
    return (type, method, kind, argTypes);
}

List<MethodDefinition> Candidates(TypeDefinition type, string method, string kind)
{
    switch (kind)
    {
        case "Getter": return SelfAndBases(type).SelectMany(t => t.Properties).Where(p => p.Name == method && p.GetMethod != null).Select(p => p.GetMethod).Take(1).ToList();
        case "Setter": return SelfAndBases(type).SelectMany(t => t.Properties).Where(p => p.Name == method && p.SetMethod != null).Select(p => p.SetMethod).Take(1).ToList();
        case "Constructor": return type.Methods.Where(m => m.IsConstructor && !m.IsStatic).ToList();
        case "StaticConstructor": return type.Methods.Where(m => m.IsConstructor && m.IsStatic).ToList();
        default:
            // Harmony looks at the type's own methods first, then walks up.
            foreach (var t in SelfAndBases(type))
            {
                var found = t.Methods.Where(m => m.Name == method).ToList();
                if (found.Count > 0) return found;
            }
            return new List<MethodDefinition>();
    }
}

foreach (var type in mod.MainModule.GetTypes())
{
    var classAttrs = type.CustomAttributes.Where(a => a.AttributeType.Name == "HarmonyPatch").ToList();
    foreach (var m in type.Methods)
    {
        var methodAttrs = m.CustomAttributes.Where(a => a.AttributeType.Name == "HarmonyPatch").ToList();
        bool isPatch = patchMethodNames.Contains(m.Name) || m.CustomAttributes.Any(a => patchMethodAttrs.Contains(a.AttributeType.Name));
        if (!isPatch || (classAttrs.Count == 0 && methodAttrs.Count == 0)) continue;
        // A class may hold several targets (one attribute per method); the method's own attributes win.
        var (target, name, kind, argTypes) = Merge(classAttrs.Concat(methodAttrs));
        string where = $"{type.Name}.{m.Name}";
        if (type.Methods.Any(x => x.Name == "TargetMethod" || x.Name == "TargetMethods")) continue;   // decided at run time
        patches++;
        var def = Def(target);
        if (target == null || (name == null && kind == "Normal"))
        {
            Problem(where, "patch attribute without a type or a method name");
            continue;
        }
        if (def == null)
        {
            Problem(where, $"type {target.FullName} is not in the game's assemblies");
            continue;
        }
        var cands = Candidates(def, name, kind);
        if (argTypes != null) cands = cands.Where(c => c.Parameters.Count == argTypes.Count && c.Parameters.Select(p => Name(p.ParameterType).TrimEnd('&')).SequenceEqual(argTypes.Select(a => Name(a).TrimEnd('&')))).ToList();
        if (cands.Count == 0)
        {
            Problem(where, $"{def.Name}.{name}{(argTypes != null ? "(" + string.Join(", ", argTypes.Select(a => a.Name)) + ")" : "")} ({kind}) does not exist");
            continue;
        }
        if (cands.Count > 1)
        {
            Problem(where, $"{def.Name}.{name} has {cands.Count} overloads and the patch names no argument types: " + string.Join(" | ", cands.Select(c => "(" + string.Join(", ", c.Parameters.Select(p => p.ParameterType.Name)) + ")")));
            continue;
        }
        var original = cands[0];
        if (original.IsAbstract || !original.HasBody) Problem(where, $"{def.Name}.{name} has no body (abstract or extern): it cannot be patched");
        if (m.Name == "Transpiler" || m.CustomAttributes.Any(a => a.AttributeType.Name == "HarmonyTranspiler" || a.AttributeType.Name == "HarmonyILManipulator")) continue;
        foreach (var p in m.Parameters)
        {
            if (special.Contains(p.Name)) continue;
            if (p.Name.StartsWith("___"))
            {
                string field = p.Name.Substring(3);
                if (!SelfAndBases(original.DeclaringType).Any(t => t.Fields.Any(f => f.Name == field)))
                    Problem(where, $"parameter {p.Name}: {original.DeclaringType.Name} has no field '{field}'");
                continue;
            }
            if (p.Name.StartsWith("__") && int.TryParse(p.Name.Substring(2), out int index))
            {
                if (index >= original.Parameters.Count) Problem(where, $"parameter {p.Name}: {def.Name}.{name} has only {original.Parameters.Count} arguments");
                continue;
            }
            if (!original.Parameters.Any(op => op.Name == p.Name))
                Problem(where, $"parameter '{p.Name}' is not an argument of {def.Name}.{name}({string.Join(", ", original.Parameters.Select(op => op.Name))})");
        }
    }
}

// Names handed over as strings: AccessTools lookups and PlayerData's by-name accessors.
var playerData = mod.MainModule.GetTypes().SelectMany(t => t.Methods).Where(x => x.HasBody).SelectMany(x => x.Body.Instructions)
    .Select(i => i.Operand as MethodReference).FirstOrDefault(r => r != null && r.DeclaringType.Name == "PlayerData")?.DeclaringType;
var playerDataDef = Def(playerData);
var byName = new HashSet<string> { "GetBool", "SetBool", "GetInt", "SetInt", "GetFloat", "SetFloat", "GetString", "SetString", "GetVariable", "SetVariable", "IncrementInt", "DecrementInt", "IntAdd" };
foreach (var type in mod.MainModule.GetTypes())
{
    foreach (var m in type.Methods.Where(x => x.HasBody))
    {
        var ins = m.Body.Instructions;
        for (int i = 0; i < ins.Count; i++)
        {
            if (ins[i].Operand is not MethodReference call) continue;
            string where = $"{type.Name}.{m.Name}";
            if (call.DeclaringType.Name == "AccessTools" && call.Parameters.Count >= 2 && call.Parameters[0].ParameterType.FullName == "System.Type" && call.Parameters[1].ParameterType.FullName == "System.String")
            {
                // ldtoken T; call GetTypeFromHandle; ldstr "name"; [more arguments]; call AccessTools.X
                TypeReference t = null;
                string name = null;
                for (int k = i - 1; k >= 0 && k >= i - 8; k--)
                {
                    if (name == null && ins[k].OpCode == OpCodes.Ldstr) name = (string)ins[k].Operand;
                    else if (ins[k].OpCode == OpCodes.Ldtoken && ins[k].Operand is TypeReference tr) { t = tr; break; }
                }
                var def = Def(t);
                if (def == null || name == null) continue;   // not constants: cannot be judged here
                lookups++;
                bool ok = call.Name switch
                {
                    "Method" or "DeclaredMethod" => SelfAndBases(def).Any(x => x.Methods.Any(mm => mm.Name == name)),
                    "Field" or "DeclaredField" or "FieldRefAccess" => SelfAndBases(def).Any(x => x.Fields.Any(f => f.Name == name)),
                    "Property" or "DeclaredProperty" or "PropertyGetter" or "PropertySetter" => SelfAndBases(def).Any(x => x.Properties.Any(pp => pp.Name == name)),
                    _ => true,
                };
                if (!ok) Problem(where, $"AccessTools.{call.Name}: {def.Name} has no '{name}'");
            }
            else if (playerDataDef != null && call.DeclaringType.Name == "PlayerData" && byName.Contains(call.Name) && call.Parameters.Count >= 1 && call.Parameters[0].ParameterType.FullName == "System.String")
            {
                // The name is the first argument: the nearest ldstr before the other arguments.
                string name = null;
                for (int k = i - 1; k >= 0 && k >= i - (2 + 2 * call.Parameters.Count); k--)
                    if (ins[k].OpCode == OpCodes.Ldstr) name = (string)ins[k].Operand;
                if (name == null) continue;
                lookups++;
                if (!playerDataDef.Fields.Any(f => f.Name == name) && !playerDataDef.Properties.Any(pp => pp.Name == name))
                    Problem(where, $"PlayerData.{call.Name}(\"{name}\"): PlayerData has no '{name}'");
            }
        }
    }
}

Console.WriteLine($"{patches} patches and {lookups} lookups by name checked, {problems} problem(s)");
return problems == 0 ? 0 : 1;
