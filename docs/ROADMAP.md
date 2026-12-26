# Development roadmap

## Milestone 0 — technical bootstrap
- [x] Lock Unity 6.7 LTS, C#, URP and hybrid GIS/manual reconstruction approach.
- [x] Add repository conventions and Git LFS attributes.
- [x] Add Unity editor version and URP package manifest.
- [x] Add metric coordinate helpers and a first road-mesh importer prototype.
- [ ] Open the project in Unity 6000.6.12f1 and verify package resolution and compilation.
- [ ] Create and assign the URP Pipeline Asset in the editor.

## Milestone 1 — verified village data
- [ ] Confirm the exact village boundary and working-area extent.
- [ ] Download and document available OSM roads, building footprints and land-use features.
- [ ] Process and reproject data in QGIS to EPSG:32635.
- [ ] Compare the prepared geometry with available aerial imagery and field references.

## Milestone 2 — first playable block
- [ ] Import a small road test area.
- [ ] Validate orientation, dimensions, road width and mesh normals.
- [ ] Add building-footprint visualization and a small set of custom building prefabs.
- [ ] Create a Bootstrap scene and a first exterior-world sector.

## Milestone 3 — village production
- [ ] Expand the map by sectors.
- [ ] Reconstruct individual houses and yards from verified references.
- [ ] Add terrain, vegetation, fences, roadside objects and lighting.
- [ ] Add sector streaming, LODs and profiling.

## Milestone 4 — gameplay
- [ ] Player controller and interaction.
- [ ] Vehicle systems and rural-road handling.
- [ ] Interiors, soundscape, weather and day/night cycle.
- [ ] Performance and visual QA on target hardware.
