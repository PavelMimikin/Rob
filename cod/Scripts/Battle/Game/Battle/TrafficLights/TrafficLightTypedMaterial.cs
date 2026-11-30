using System;
using UnityEngine;

namespace Game.Battle.TrafficLights
{
	[Serializable]
	public class TrafficLightTypedMaterial
	{
		public Material Material;

		public TrafficLightType TrafficLightType;

		public MeshRenderer[] MeshRenderers;

		public TrafficLightTypedMaterial(Material material, TrafficLightType trafficLightType, MeshRenderer[] meshRenderers)
		{
		}
	}
}
