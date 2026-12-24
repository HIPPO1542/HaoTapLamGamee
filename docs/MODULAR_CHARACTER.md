# Modular character rendering

Unity 6000.7 uses the existing PlayerAnimator, PlayerMotor2D and FlightFx. No scene or prefab edits are required. OriginJourney.Begin attaches CharacterEquipment to players with a PlayerAnimator. A standalone player can add CharacterEquipment beside a configured PlayerAnimator.

## Try it

Open Map_KhoiDau, enter Play Mode, choose **Hào Test • Không lưu** and focus the Game view. The demo runs only in the Unity Editor on the trial account.

| Key | Result |
| --- | --- |
| F2 | Open the demo in live mode or close it and restore the underlying outfit |
| F3 | Cycle live → IDLE → WALK → JUMP → FALL → FLY → ATTACK → CAST → live |
| F4 | Cycle mirrored → unmirrored → follow player |
| Z / X | Toggle face / hair |
| C / V | Toggle coat / trousers |
| B | Toggle belt charm |
| F5 | Toggle the Hoàng hôn costume over individual layers |

In live mode move, jump, fly or strike with normal controls. Change a part mid-strike. The animation should keep playing and the charm should be hidden during melee. Forced poses loop visually without changing the motor or triggering skills.

## Runtime use

```csharp
var outfit = player.GetComponent<MaPhap.Player.CharacterEquipment>();
if (outfit.TryEquip(103)) Debug.Log("Silver hair equipped");
outfit.TryEquip(105);
outfit.UnequipCostume();
outfit.Unequip(MaPhap.Player.PartSlot.hair);
```

TryEquip takes an item ID. Unknown IDs, unavailable part IDs and slot mismatches return false. Item 0 is valid. The slot priority is demo costume, demo layer, runtime costume, individual override, worn gear, then default part. With no modular layers selected and the demo closed the full-body renderer resumes. Runtime costumes last for the component lifetime. The existing inventory owns saved gear and stat calculations. Catalog stats are descriptive only. Body and leg IDs follow OriginBag.GearId for all five elements. Sample outfit colors are shared across elements.

## Authoring

The Unity Resources root is Assets/_Project/Data/Resources. Restart Play Mode after changing a catalog.

* data/parts.json contains defaults, parts and costumes. Each partId identifies a type and an array pi of crops. Each crop has an integer id, dx and dy. The offsets locate the lower-left edge relative to the player pivot, with positive Y up. Use -1 to omit optional layers. Part 0 is valid.
* assets/parts/1000.png through 1317.png are sample crops derived from StrideArt. Import as Sprite (Single), centered pivot, 32 PPU, Point, no compression or mipmaps.
* data/CharPoseTable.json defines poses with state, fps and frames. Each frame includes zero-based headIdx, bodyIdx, legIdx, hairIdx and weaponIdx. All variants of a slot must support its indices. The renderer adds offsetX and offsetY and half the sprite dimensions to the crop origin before dividing by 32. Facing left negates the entire X coordinate and flips the sprite. Live actions follow normalized clip time. Airborne poses follow jump and landing milestones.
* data/items.json contains items with id, code, name, slot, element, rarity, iconPath, partId, stats and description. Hair uses the head item slot and hair part type. Item IDs 100–104 select face, coat, trousers, hair and charm. Item 105 resolves costume 600, a list of part IDs with at most one part per layer. Removing a costume reveals the latest individual selections.
* [Item conversion guide](../Tools/rework_items/README.md) covers icon processing, metadata and ID remapping.

## File manifest

Paths below are relative to Assets/_Project. Unity assets and folders have matching .meta files.

| File | Change |
| --- | --- |
| Scripts/Client/Characters/PlayerAnimator.cs | Exposes the existing renderer, pose clock, air milestone and action progress |
| Scripts/World/OriginJourney.cs | Installs equipment and trial demo, synchronizes inventory after loading and equipping |
| Scripts/World/OriginJourney.Campaign.cs | Synchronizes equipment after forging or auto-equipping |
| Scripts/Client/Characters/Modular/CharacterData.cs | JSON models, pose and slot enums |
| Scripts/Client/Characters/Modular/CharacterCatalog.cs | JSON parsing, validation and sprite cache |
| Scripts/Client/Characters/Modular/CharPoseController.cs | Live and preview pose sampling |
| Scripts/Client/Characters/Modular/CharacterPartRenderer.cs | Five sorted renderers, mirroring and restoration |
| Scripts/Client/Characters/Modular/CharacterEquipment.cs | Inventory, costume, preview and default resolution |
| Scripts/Client/Characters/Modular/CharacterDemo.cs | Trial account controls and key legend |
| Data/Resources/data/parts.json | Ten part definitions |
| Data/Resources/data/items.json | Ten gear entries, five single layers and a costume |
| Data/Resources/data/CharPoseTable.json | Seven core poses plus landing, hovering, rising, kicking, finishing and hurt |
| Data/Resources/assets/parts/1000.png … 1317.png | 318 cropped textures shared across poses |
| Tests/PlayMode/ModularCharacterTests.cs | Sprite settings, cache, gear restoration, mirroring and mid-strike swaps |

This guide lives at docs/MODULAR_CHARACTER.md. Run ModularCharacterTests in the PlayMode tab of Unity Test Runner.
