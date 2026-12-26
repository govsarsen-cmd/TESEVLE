# GIS data

This folder separates source GIS data from data prepared for Unity.

Suggested structure:

- `Source/` — untouched downloads and source metadata. Do not silently overwrite source files.
- `Processed/` — cleaned, reprojected, clipped and normalized data intended for the game.

## Runtime road JSON contract

The runtime road importer expects a normalized JSON TextAsset with:

- `crs`: `EPSG:32635`
- `originEasting` and `originNorthing`: the local world's projected origin, in metres
- `roads[]`: road features with `id`, `name`, `highway`, `widthMeters` and `points[]`
- each point: absolute projected `easting` and `northing` values

`Processed/roads.demo.json` is a synthetic test line only. It is deliberately labelled as demo data and is **not** a road surveyed or mapped in Teshevle. Use it only to verify that the importer creates a mesh.

No real village geometry is included yet. Add datasets only after checking coverage, date, provenance and licence. For OpenStreetMap data, include the required attribution and comply with ODbL.
