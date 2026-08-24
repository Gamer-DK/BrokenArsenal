# Broken Arsenal memory

## Session summary

- Created `ReflectieVerslag.docx` as a reflection-report template based on the manual's reflection requirements: at least five feedback points, product reflection, process reflection, improvement proposals, and rubric follow-up.
- Rechecked the current clean-code changes. Target null checks were added to the standard/offensive/opportunistic fire controls, effect initialization now guards a missing combat state, input device detection was tightened, and `RetaliateFireControll` now has a removal method. `Character` still combines several responsibilities, and the retaliation event lifecycle is not yet wired to call the new removal method.
- Keep `Character` and `RetaliateFireControll` as explicit reflection topics because they remain difficult and incomplete.

- Removed the extra `ChooseTarget(Character)` overload from the `FireControl` hierarchy and renamed the retaliation damage handler to avoid UnityEvent reflection ambiguity in the Inspector.
- Checked the `Arena` scene wiring: `GameResolutionSystem` is serialized into the win bar, `OnPlayerWin` loads scene index `3`, `OnEnemyWin` loads scene index `4`, and the current team mapping in the scene uses `teamID: 1` for the player side and `teamID: 0` for the enemy side.
- Confirmed `WinScreen.unity` and `LoseScreen.unity` both route their main button through `SwitchScene.GoToScene(int)`.
- Rechecked the manual/rubric pass with portfolio excluded; the remaining open items are mainly user-story documentation, reflection evidence, assessment completeness, and unfinished reusable-system TODOs.
- Updated `Agents.md` wording for the rubric closeout instruction so future reports clearly separate what the project already has from what is still missing.
- Translated and reformatted `Assets/Agents/UserStories.md` to English.
- Clarified the weapon initialization shape: `Weapon.Initionalize` was sealed to keep shared equip/rune setup in the base weapon, which prevents `Sword` from overriding that method directly.
- Reviewed the weapon/rune implementation against the manual and rubric: the scene currently shows 1 `Fist`, 3 `Sword`, and 3 rune/effect setups in `Arena.unity`, but the subsystem is still below the project-wide 20-reuse target by itself.
- Confirmed a likely rune-effect lifecycle issue: `Rune.ApplyEffect` and `Effect.InitionalizeEffect` both subscribe the same effect to `Combat.OnStartTurn`, which can cause double application per turn.
- Noted cleanup issues in the weapon/rune code: `BaseRune.cs` defines `class Rune`, several names are misspelled (`Initionalize`, `CoppyDataFrom`, `Poisen`, `RemoveCompoment`), and the weapon/rune flow still needs clearer ownership of the target/hand wiring.

## Relevant chapters

- Fire controls and combat event wiring
- UI and game resolution
- User stories and documentation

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
- `Assets/Scripts/Weapons/Fist.cs` and `Assets/Scripts/Weapons/Weapon.cs`: the project currently has only one concrete weapon component, and `Arena.unity` serializes that `Fist` component once; adding a single new weapon script would not by itself satisfy the 20-reuse rubric item.
- `Assets/Scripts/Weapons/Sword.cs`, `Assets/Scripts/Runes/BaseRune.cs`, and `Assets/Scripts/Runes/Effect.cs`: rune application currently risks double-subscribing effects to `Combat.OnStartTurn`.
- `Assets/Scripts/Runes/BaseRune.cs`: the class/file naming is still confusing because `BaseRune.cs` contains `class Rune`.
- `Assets/Resources/Prefabs/FireControl.prefab` already contains multiple reusable fire-control configurations (`StandardFireControll`, `DevenciveFireControll`, `OppertunicFireControll`, `RetaliateFireControll`) plus the shared `SelectableObject` and `SelectFireControlInteract` helpers, and those same helpers are repeated again in `Arena.unity`.
- `Assets/Scripts/Card/BaseCard.cs` and `Assets/Scripts/UI/Inventory/CharacterBuilder.cs`: the inventory/card drop flow still needs a real `IAmInventory` implementation and a complete copy/add path.
- `Assets/Scripts/Runes/BaseRune.cs`: rune apply/copy flow still needs to copy data into the new effect instance instead of copying the new instance into itself.
- `Assets/Scripts/InputSystems/InputManager.cs`: input switching still needs a guard so the active input component is only replaced when the detected device changes.
