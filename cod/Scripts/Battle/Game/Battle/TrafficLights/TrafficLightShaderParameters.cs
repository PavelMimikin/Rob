using System;
using UnityEngine;

namespace Game.Battle.TrafficLights
{
	[Serializable]
	public class TrafficLightShaderParameters
	{
		[field: SerializeField]
		public float GlowValue { get; private set; }

		[field: SerializeField]
		public bool UseBlink { get; private set; }
	}
}
