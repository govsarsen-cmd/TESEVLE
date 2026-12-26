using System;
using System.Collections.Generic;
using Teshevle.World.Coordinates;
using UnityEngine;
using UnityEngine.Rendering;

namespace Teshevle.World.Roads
{
    /// <summary>
    /// Builds simple road-surface meshes from normalized metric GIS JSON.
    /// Attach this component beside a WorldOrigin and assign the JSON TextAsset.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(WorldOrigin))]
    public sealed class RoadNetworkImporter : MonoBehaviour
    {
        private const string GeneratedRootName = "Generated_Road_Network";
        private const float DefaultRoadWidthMeters = 3.5f;

        [Header("Input")]
        [SerializeField] private TextAsset _roadNetworkJson;
        [SerializeField] private Material _roadMaterial;

        [Header("Geometry")]
        [SerializeField, Min(0.01f)] private float _uvMetersPerRepeat = 8f;
        [SerializeField] private float _surfaceOffset = 0.025f;
        [SerializeField] private bool _generateMeshColliders;
        [SerializeField] private bool _buildOnStart = true;

        private WorldOrigin _worldOrigin;
        private Material _fallbackRoadMaterial;

        private void Awake()
        {
            CacheWorldOrigin();
        }

        private void Start()
        {
            if (_buildOnStart && _roadNetworkJson != null)
            {
                BuildRoadNetwork();
            }
        }

        [ContextMenu("Build road network from JSON")]
        public void BuildRoadNetwork()
        {
            if (_roadNetworkJson == null)
            {
                Debug.LogError("RoadNetworkImporter: assign a road network JSON TextAsset.", this);
                return;
            }

            CacheWorldOrigin();

            RoadNetworkData data;
            try
            {
                data = JsonUtility.FromJson<RoadNetworkData>(_roadNetworkJson.text);
            }
            catch (Exception exception)
            {
                Debug.LogError($"RoadNetworkImporter: JSON parsing failed. {exception.Message}", this);
                return;
            }

            if (data == null || data.roads == null)
            {
                Debug.LogError("RoadNetworkImporter: JSON has no valid 'roads' array.", this);
                return;
            }

            if (!string.Equals(
                    data.crs,
                    WorldOrigin.RequiredCoordinateReferenceSystem,
                    StringComparison.OrdinalIgnoreCase))
            {
                Debug.LogError(
                    $"RoadNetworkImporter: expected {WorldOrigin.RequiredCoordinateReferenceSystem}, got '{data.crs}'. " +
                    "Reproject the source data in QGIS before importing.",
                    this);
                return;
            }

            _worldOrigin.SetOrigin(data.originEasting, data.originNorthing);
            RemovePreviousGeneratedRoads();

            GameObject generatedRoot = new GameObject(GeneratedRootName);
            generatedRoot.transform.SetParent(transform, false);

            Material material = GetRoadMaterial();
            if (material == null)
            {
                DestroyGeneratedObject(generatedRoot);
                Debug.LogError("RoadNetworkImporter: no compatible road shader is available.", this);
                return;
            }

            int createdRoads = 0;
            int skippedRoads = 0;

            for (int i = 0; i < data.roads.Length; i++)
            {
                RoadFeature feature = data.roads[i];
                if (feature == null || feature.points == null || feature.points.Length < 2)
                {
                    skippedRoads++;
                    continue;
                }

                List<Vector3> localPoints = ConvertPoints(feature.points);
                if (localPoints.Count < 2)
                {
                    skippedRoads++;
                    continue;
                }

                float width = feature.widthMeters > 0.1f
                    ? Mathf.Max(1f, feature.widthMeters)
                    : DefaultRoadWidthMeters;

                Mesh mesh = BuildRoadMesh(localPoints, width);
                if (mesh == null)
                {
                    skippedRoads++;
                    continue;
                }

                string roadId = string.IsNullOrWhiteSpace(feature.id)
                    ? $"road_{i:0000}"
                    : feature.id;
                string roadName = string.IsNullOrWhiteSpace(feature.name)
                    ? roadId
                    : feature.name;

                GameObject roadObject = new GameObject($"{roadName}_{roadId}");
                roadObject.transform.SetParent(generatedRoot.transform, false);

                MeshFilter meshFilter = roadObject.AddComponent<MeshFilter>();
                MeshRenderer meshRenderer = roadObject.AddComponent<MeshRenderer>();
                meshFilter.sharedMesh = mesh;
                meshRenderer.sharedMaterial = material;
                meshRenderer.receiveShadows = true;

                if (_generateMeshColliders)
                {
                    MeshCollider meshCollider = roadObject.AddComponent<MeshCollider>();
                    meshCollider.sharedMesh = mesh;
                }

                createdRoads++;
            }

            Debug.Log(
                $"RoadNetworkImporter: generated {createdRoads} road meshes; skipped {skippedRoads} invalid features.",
                this);
        }

        private void CacheWorldOrigin()
        {
            if (_worldOrigin == null)
            {
                _worldOrigin = GetComponent<WorldOrigin>();
            }
        }

        private List<Vector3> ConvertPoints(MapPoint[] points)
        {
            List<Vector3> result = new List<Vector3>(points.Length);

            for (int i = 0; i < points.Length; i++)
            {
                Vector3 localPoint = _worldOrigin.ToUnityPosition(points[i], _surfaceOffset);

                if (result.Count == 0 ||
                    (result[result.Count - 1] - localPoint).sqrMagnitude > 0.0001f)
                {
                    result.Add(localPoint);
                }
            }

            return result;
        }

        private Mesh BuildRoadMesh(IReadOnlyList<Vector3> points, float widthMeters)
        {
            if (points == null || points.Count < 2)
            {
                return null;
            }

            int pointCount = points.Count;
            Vector3[] vertices = new Vector3[pointCount * 2];
            Vector2[] uvs = new Vector2[pointCount * 2];
            int[] triangles = new int[(pointCount - 1) * 6];

            float halfWidth = widthMeters * 0.5f;
            float distanceAlongRoad = 0f;
            float uvScale = Mathf.Max(0.01f, _uvMetersPerRepeat);

            for (int i = 0; i < pointCount; i++)
            {
                if (i > 0)
                {
                    distanceAlongRoad += Vector3.Distance(points[i - 1], points[i]);
                }

                Vector3 tangent;
                if (i == 0)
                {
                    tangent = points[1] - points[0];
                }
                else if (i == pointCount - 1)
                {
                    tangent = points[i] - points[i - 1];
                }
                else
                {
                    tangent = points[i + 1] - points[i - 1];
                }

                if (tangent.sqrMagnitude < 0.0001f)
                {
                    tangent = points[Mathf.Min(i + 1, pointCount - 1)] -
                              points[Mathf.Max(i - 1, 0)];
                }

                tangent.y = 0f;
                tangent.Normalize();

                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
                if (side.sqrMagnitude < 0.0001f)
                {
                    side = Vector3.right;
                }

                Vector3 center = points[i];
                vertices[i * 2] = center - side * halfWidth;
                vertices[(i * 2) + 1] = center + side * halfWidth;

                float v = distanceAlongRoad / uvScale;
                uvs[i * 2] = new Vector2(0f, v);
                uvs[(i * 2) + 1] = new Vector2(1f, v);
            }

            int triangleIndex = 0;
            for (int i = 0; i < pointCount - 1; i++)
            {
                int left = i * 2;
                int right = left + 1;
                int nextLeft = left + 2;
                int nextRight = left + 3;

                triangles[triangleIndex++] = left;
                triangles[triangleIndex++] = nextLeft;
                triangles[triangleIndex++] = right;

                triangles[triangleIndex++] = right;
                triangles[triangleIndex++] = nextLeft;
                triangles[triangleIndex++] = nextRight;
            }

            Mesh mesh = new Mesh
            {
                name = "Teshevle_Road_Surface"
            };

            if (vertices.Length > 65535)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }

            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private Material GetRoadMaterial()
        {
            if (_roadMaterial != null)
            {
                return _roadMaterial;
            }

            if (_fallbackRoadMaterial != null)
            {
                return _fallbackRoadMaterial;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            if (shader == null)
            {
                return null;
            }

            _fallbackRoadMaterial = new Material(shader)
            {
                name = "Teshevle_Road_Fallback"
            };
            _fallbackRoadMaterial.color = new Color(0.16f, 0.16f, 0.15f);

            return _fallbackRoadMaterial;
        }

        private void RemovePreviousGeneratedRoads()
        {
            Transform previous = transform.Find(GeneratedRootName);
            if (previous != null)
            {
                DestroyGeneratedObject(previous.gameObject);
            }
        }

        private static void DestroyGeneratedObject(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }

        private void OnDestroy()
        {
            if (_fallbackRoadMaterial != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_fallbackRoadMaterial);
                }
                else
                {
                    DestroyImmediate(_fallbackRoadMaterial);
                }
            }
        }
    }
}
