using UnityEngine;

namespace Teshevle.World.Coordinates
{
    /// <summary>
    /// Converts projected GIS coordinates into Unity's local X/Z space.
    /// Large UTM values are kept as doubles until the local-origin offset is applied.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldOrigin : MonoBehaviour
    {
        public const string RequiredCoordinateReferenceSystem = "EPSG:32635";

        [SerializeField] private double _originEasting;
        [SerializeField] private double _originNorthing;

        public double OriginEasting => _originEasting;
        public double OriginNorthing => _originNorthing;

        public void SetOrigin(double easting, double northing)
        {
            _originEasting = easting;
            _originNorthing = northing;
        }

        public Vector3 ToUnityPosition(MapPoint point, float elevationMeters = 0f)
        {
            return new Vector3(
                (float)(point.easting - _originEasting),
                elevationMeters,
                (float)(point.northing - _originNorthing));
        }

        public MapPoint ToMapPoint(Vector3 unityPosition)
        {
            return new MapPoint(
                _originEasting + unityPosition.x,
                _originNorthing + unityPosition.z);
        }
    }
}
