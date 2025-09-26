# Sproject Module Index

## Core
**Purpose:** Shared services, interfaces, and bootstrap logic  
**Location:** Assets/Core/  
**Key Components:** Bootstrap, Services, Interfaces, Util  
**Dependencies:** None (root module)

## Story Module  
**Purpose:** Main narrative system and choice mechanics  
**Location:** Assets/Features/Story/  
**Key Prefabs:** StoryPanel, ChoicePanel, ChoiceButton  
**Sandbox:** Story_Sandbox.unity  
**Core Dependencies:** IStoryService, IEventBus

## Combat Module
**Purpose:** Card-based combat with energy system  
**Location:** Assets/Features/Combat/  
**Key Prefabs:** CombatPanel, CardView, MonsterView  
**Sandbox:** Combat_Sandbox.unity  
**Core Dependencies:** ICombatService, ICardManager  
**Critical Features:** CriticalZone, CardReveal, Combo, CPAssist

## Rank Module
**Purpose:** Player ranking and statistics tracking  
**Location:** Assets/Features/Rank/  
**Key Prefabs:** RankPanel, RankEntry  
**Sandbox:** Rank_Sandbox.unity  
**Core Dependencies:** IDataService, IPlayerStats

## Compendium Module  
**Purpose:** Collection and achievement system  
**Location:** Assets/Features/Compendium/  
**Key Prefabs:** CompendiumPanel, EntryCard  
**Sandbox:** Compendium_Sandbox.unity  
**Core Dependencies:** ICollectionService, IUnlockManager

## CharSelect Module
**Purpose:** Character selection interface  
**Location:** Assets/Features/CharSelect/  
**Key Prefabs:** CharSelectPanel, CharacterPreview  
**Sandbox:** CharSelect_Sandbox.unity  
**Core Dependencies:** ICharacterService, IGameSession

---
*Note: Feature modules must not reference each other directly. All cross-feature communication goes through Core interfaces.*