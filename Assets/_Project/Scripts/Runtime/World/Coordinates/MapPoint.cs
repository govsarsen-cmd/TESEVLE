using System;
using UnityEngine;

namespace Teshevle.World.Coordinates
{
    /// <summary>
    /// A point in the project's projected metric coordinate system.
    /// The project uses WGS 84 / UTM zone 35N (EPSG:32635).
    /// </summary>
    [Serializable]
    public struct MapPoint
    {
        public double easting;
        public double northing;

        public MapPoint(double easting, double northing)
        {
            this.easting = easting;
            this.northing = northing;
        }
    }
}
