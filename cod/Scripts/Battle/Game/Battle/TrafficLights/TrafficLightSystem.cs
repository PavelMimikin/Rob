using System;

namespace Game.Battle.TrafficLights
{
	[Serializable]
	public class TrafficLightSystem
	{
		public TrafficLightTypedMaterial[] TrafficLightTypedMaterials;

		public TrafficLightSystemType TrafficLightSystemType;

		public TrafficLightSystem(TrafficLightTypedMaterial[] trafficLightTypedMaterials, TrafficLightSystemType trafficLightSystemType)
		{
		}
	}
}
