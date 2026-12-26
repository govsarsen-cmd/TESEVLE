using System;
using Teshevle.World.Coordinates;

namespace Teshevle.World.Roads
{
    /// <summary>
    /// Import DTO for the project's normalized road JSON.
    /// Coordinates are absolute EPSG:32635 easting/northing values.
    /// </summary>
    [Serializable]
    public sealed class RoadNetworkData
    {
        public string crs = WorldOrigin.RequiredCoordinateReferenceSystem;
        public double originEasting;
        public double originNorthing;
        public RoadFeature[] roads = Array.Empty<RoadFeature>();
    }

    [Serializable]
    public sealed class RoadFeature
    {
        public string id;
        public string name;
        public string highway;
        public float widthMeters;
        public MapPoint[] points = Array.Empty<MapPoint>();
    }
}
