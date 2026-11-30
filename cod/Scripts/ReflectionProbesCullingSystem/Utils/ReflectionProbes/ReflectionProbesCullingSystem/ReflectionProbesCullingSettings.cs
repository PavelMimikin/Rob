using UnityEngine;

namespace Utils.ReflectionProbes.ReflectionProbesCullingSystem
{
	[CreateAssetMenu(fileName = "ReflectionProbesCullingSettings", menuName = "ScriptableObjects/ReflectionProbes/ReflectionProbesCullingSettings", order = 0)]
	public class ReflectionProbesCullingSettings : ScriptableObject
	{
		public float DisableDistance;
	}
}
