# GIS data pipeline

## Coordinate reference system

Use **WGS 84 / UTM zone 35N (EPSG:32635)** for the local area around Teshevle. It provides metre-based projected coordinates suitable for measuring roads, building footprints and parcel spacing.

The Unity world must not use raw longitude/latitude as world units. Keep projected coordinates as doubles until subtracting the chosen world origin, then convert the local offsets to Unity floats:

- Unity X = easting - origin easting
- Unity Z = northing - origin northing
- Unity Y = elevation in metres

## Source and preparation

1. Query available OpenStreetMap features for roads, building footprints, land use and water features.
2. Keep the untouched source extract and its metadata in a separate source-data location.
3. Open the source in QGIS and inspect missing geometry, duplicates, invalid polygons, tags and coverage.
4. Reproject to EPSG:32635.
5. Choose a stable local origin near the centre of the playable area.
6. Export prepared features into the project's normalized exchange format.
7. Validate scale, north orientation and alignment against a trusted map before building the full world.

## Current road JSON contract

The first runtime prototype consumes a normalized JSON object:

```json
{
  "crs": "EPSG:32635",
  "originEasting": 400000.0,
  "originNorthing": 5900000.0,
  "roads": [
    {
      "id": "osm-way-123",
      "name": "Example road",
      "highway": "residential",
      "widthMeters": 4.5,
      "points": [
        { "easting": 400000.0, "northing": 5900000.0 },
        { "easting": 400025.0, "northing": 5900012.0 }
      ]
    }
  ]
}
```

The numbers in this example are illustrative only; they are not a measured location or road from Teshevle. Do not ship the example as village data.

## Important limits

- OSM completeness varies: an unmarked house or road is not proof that it does not exist.
- OSM footprints do not reveal roof shape, facade material, window placement or interior layout.
- Road width and surface tags may be absent or approximate; verify them separately.
- Aerial imagery, DEM, photos and third-party datasets each have their own licensing and attribution terms.

## Attribution

When OSM data is used, provide visible attribution such as **© OpenStreetMap contributors** and follow the ODbL requirements. Keep an accompanying provenance note containing the extract date, query or bounding box, source URL and licence.
