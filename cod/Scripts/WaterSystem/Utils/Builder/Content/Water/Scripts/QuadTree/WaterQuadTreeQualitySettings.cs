using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.QuadTree
{
	[CreateAssetMenu(fileName = "WaterQuadTreeQualitySettings", menuName = "ScriptableObjects/Water/QuadtreeQualitySettings", order = 0)]
	public class WaterQuadTreeQualitySettings : ScriptableObject
	{
		public float[] NodeSwitchDistances;

		public float[] NodeSwitchDistancesAboveTerrain;

		public float NodeSwitchDistanceMinHeight;

		public float NodeSwitchDistanceMaxHeight;
	}
}
