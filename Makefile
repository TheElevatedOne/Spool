# Build, install and package Spool.
#
#   make build       Build the plugin (bin/Release)
#   make install     Build and copy into an r2modman profile
#   make uninstall   Remove from that profile
#   make package     Build the Thunderstore zip into dist/ (see package.sh)
#   make check       After a game update: check every patch target and every name Spool uses against the game
#   make clean       Remove build output
#
# Paths can be overridden: make install PROFILE_DIR=/path/to/r2modman/profile
SILKSONG_DIR ?= $(HOME)/.local/share/Steam/steamapps/common/Hollow Knight Silksong
PROFILE_DIR  ?= $(HOME)/.config/r2modmanPlus-local/HollowKnightSilksong/profiles/Default
CONFIG       ?= Release

NAMESPACE := $(shell bash -c 'source ./thunderstore.conf && echo $$NAMESPACE')
NAME      := $(shell bash -c 'source ./thunderstore.conf && echo $$NAME')
VERSION   := $(shell bash -c 'source ./thunderstore.conf && echo $$VERSION')

DLL         := bin/$(CONFIG)/$(NAME).dll
INSTALL_DIR := $(PROFILE_DIR)/BepInEx/plugins/$(NAMESPACE)-$(NAME)

.PHONY: all build install uninstall package check clean

all: build

build:
	dotnet build -c $(CONFIG) -p:Version=$(VERSION) -p:SilksongDir="$(SILKSONG_DIR)" -p:ProfileDir="$(PROFILE_DIR)"

install: build
	mkdir -p "$(INSTALL_DIR)/languages"
	cp "$(DLL)" icon.png "$(INSTALL_DIR)/"
	cp languages/*.json "$(INSTALL_DIR)/languages/"
	@echo "Installed to $(INSTALL_DIR)"

uninstall:
	rm -rf "$(INSTALL_DIR)"

package: build
	./package.sh "$(DLL)"

# Neither starts the game. PatchCheck reads the assemblies (what Harmony would resolve at start-up); NameCheck
# searches the game's data for PlayMaker state, event, object, tool and sprite names (needs python UnityPy).
PYTHON ?= python3
check: build
	dotnet run --project tests/PatchCheck -p:ProfileDir="$(PROFILE_DIR)" -- "$(DLL)" \
		"$(SILKSONG_DIR)/Hollow Knight Silksong_Data/Managed" "$(PROFILE_DIR)/BepInEx/core" \
		"$(PROFILE_DIR)/BepInEx/plugins/silksong_modding-ModMenu"
	@if $(PYTHON) -c "import UnityPy" 2>/dev/null; then \
		$(PYTHON) -W ignore tests/NameCheck/namecheck.py src "$(SILKSONG_DIR)"; \
	else echo "NameCheck skipped: $(PYTHON) has no UnityPy (pip install UnityPy, or make check PYTHON=/path/to/venv/bin/python)"; fi

clean:
	dotnet clean -c $(CONFIG) >/dev/null
	rm -rf bin obj dist
