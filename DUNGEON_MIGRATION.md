# Dungeon migration test branch

Open Assets/Scenes/Dungeon.unity and press Play. The existing Base scene remains the startup scene.
- WASD or arrow keys: cardinal grid movement; bump a skeleton to begin automatic combat.
- F: flee; combat restores both actors to their original grid cells.
- N: next floor once all enemies are defeated.
- R: restart after defeat.

The Main Camera's DungeonSession is a composition root; it creates the Grid, tilemaps, player and enemies at runtime. Select the CaveRoom asset in Assets/Resources/Rooms to change random-walk length, iterations, seed-independent spawn weights and enemy cap. The seed is on DungeonSession. EnemyData assets can define base stats, floor multipliers, affinity and visuals. Skeleton uses temporary default stats.

Assign a Weapon or armor assets to DungeonSession's starting equipment fields. EquipmentManager includes both equipment and enchantment stats. The weapon enchantment determines attack affinity; chestplate enchantment determines defense affinity. Critical chance and lifesteal use fractions (0.1 = 10%); critical damage is a multiplier. Attack Speed is hits per second and Move Speed scales the step duration. All weapon types currently share the auto-attack; unique ranged/magic behaviors and enchantment crafting UI are not implemented.

The donor's random walk, directional wall placement, weighted enemy spawn, animations, grid movement and real-time bump combat were reused/adapted. No donor spells, dataflow components, spell UI, skill tree, loot tables or status effects were imported. The donor's EnemyAI was an empty stub; enemies remain stationary until engaged.

Tools > MagiCrafter > Run Dungeon Migration Checks runs deterministic map connectivity, wall separation, elemental damage and equipment/stat isolation checks in the editor. Play-mode checklist: inspect tile rendering; move against walls; engage/flee/reengage; kill enemy; clear a floor; die/restart; assign enchanted gear and confirm damage/HUD.
