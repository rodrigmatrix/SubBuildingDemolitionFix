# SubBuildingDemolitionFix

A Cities: Skylines II mod that fixes orphaned upgrades, surfaces, underground tracks, and props when demolishing buildings or upgrades, and re-enables the Delete action button in the Selected Info Panel for static objects and areas.

## Features
- **Re-Enable Delete Button**: Unlocks the Delete action button in the Selected Info Panel for static objects and areas (props, surfaces, sub-buildings, trees, etc.). Citizens, vehicles and networks keep the game's own behavior.
- **Recursive Demolition**: Completely deletes installed upgrades and any nested sub-upgrades when a parent building or upgrade is deleted.
- **Sub-Object Cleanup**: Cleans up attached sub-buildings, decorative props, and lights.
- **Surface & Track Cleanup**: Safely cleans up orphaned surfaces and underground tracks/roads through the game's sub-element pipeline without breaking network graph topology.
- **Universal Safety**: Works both immediately when clicking "Delete" in the Selected Info Panel and as a background ECS system (`SubBuildingDemolitionSystem`) for deletions originating from any other source.

## Requirements
- Cities: Skylines II
- Harmony (included via BepInEx / PDX Mods dependency)
