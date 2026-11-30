using Unity.Mathematics;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree
{
	[CreateAssetMenu(fileName = "WaterQuadtreeSettings", menuName = "ScriptableObjects/Water/QuadtreeSettings", order = 0)]
	public class WaterQuadTreeSettings : ScriptableObject
	{
		public int SmallestMeshVerticesPerSide;

		public int SmallestMeshSize;

		public int QuadTreeDeepness;

		public int QuadTreeRootNodesPerSideCount;

		public int QuadTreeDeepnessSimpleQuadsMeshesLast;

		public int2 Offset;

		[Tooltip("Ноды разделяются на дополнительные ноды только если расстояние до берега меньше либо равно NearShoreDistance.")]
		public float NearShoreDistance;

		[Tooltip("Ноды не создаются если расстояние в глубь терренйна больше FarFromShoreDistance.")]
		public float FarFromShoreDistance;

		[Tooltip("Высота террейна с которой ноды не создаются под ним.")]
		public float TerrainHeightToHideWater;
	}
}
