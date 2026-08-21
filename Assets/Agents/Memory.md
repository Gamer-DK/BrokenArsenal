# Broken Arsenal memory

## Session summary

- Removed the extra `ChooseTarget(Character)` overload from the `FireControl` hierarchy and renamed the retaliation damage handler to avoid UnityEvent reflection ambiguity in the Inspector.

## Relevant chapters

- Fire controls and combat event wiring

## Cleanup rules

- Leave commented-out code as is.
- Remove runtime debug statements unless they are `Debug.LogWarning` or `Debug.LogError`. debug statements that are commented-out are included.
- Move every `TODO:` or `ToDo:` note out of code and into this memory file with context.
- All variable names will be named with camelCasing.
- All classes, functions, public variables, and files will be named with PascalCasing.
- When finding a fiolation of the Clean code expectations in Agents.md comment it out and report it to the user.

## Active TODOs

- `Assets/Scripts/FireControlls/FireControl.cs`: fire-back behaviour still needs to be implemented when a character is attacked.
- `Assets/Scripts/FireControlls/RetaliateFireControll.cs`: retaliate behaviour still needs to be implemented when the character attacks an opponent.
- `Assets/Scripts/FireControlls/StandaardFireControll.cs`: random attack and movement behaviour still needs to be implemented.
- `Assets/Scripts/FireControlls/StandaardFireControll.cs`: target-search coroutine still needs safer start/stop handling so the running search loop is not duplicated.
- `Assets/Scripts/FireControlls/DevenciveFireControll.cs`: defensive fire-control behavior and copy data handling still need a real implementation.
- `Assets/Scripts/StateMachines/Game/Combat.cs`: characters still need to be activated at the start of combat.
- `Assets/Scripts/UI/LoadScreen.cs`: temporary load screen code should later be replaced with animation-based open/close behaviour.
- `Assets/Scripts/CharacterScripts/Character.cs`: armor damage amplification still needs to be calculated; fire control, movement logic, and fight logic still need to be added.
- `Assets/Scripts/CharacterScripts/Character.cs`: Hand needs to be searched and stored using a Hand component
- `Assets/Scripts/CharacterScripts/Character.cs` and `Assets/Scripts/CharacterScripts/CharacterClasses/Warior.cs`: armor interfaces still need concrete implementations so the damage-amplifier branches are actually reachable.
- `Assets/Scripts/Weapons/Weapon.cs`: rune effects still need a base application system on targets.
- `Assets/Scripts/Card/BaseCard.cs` and `Assets/Scripts/UI/Inventory/CharacterBuilder.cs`: the inventory/card drop flow still needs a real `IAmInventory` implementation and a complete copy/add path.
- `Assets/Scripts/Runes/BaseRune.cs`: rune apply/copy flow still needs to copy data into the new effect instance instead of copying the new instance into itself.
- `Assets/Scripts/InputSystems/InputManager.cs`: input switching still needs a guard so the active input component is only replaced when the detected device changes.
