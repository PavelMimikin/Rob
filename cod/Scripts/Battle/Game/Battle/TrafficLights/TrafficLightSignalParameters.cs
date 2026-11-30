using System;
using UnityEngine;

namespace Game.Battle.TrafficLights
{
	[Serializable]
	public class TrafficLightSignalParameters
	{
		[SerializeField]
		private TrafficLightShaderParameters _permitMove;

		[SerializeField]
		private TrafficLightShaderParameters _warning;

		[SerializeField]
		private TrafficLightShaderParameters _forbidding;

		public TrafficLightShaderParameters TrafficLightShaderParameters(TrafficLightSignalType trafficLightSignalType)
		{
			return null;
		}
	}
}
