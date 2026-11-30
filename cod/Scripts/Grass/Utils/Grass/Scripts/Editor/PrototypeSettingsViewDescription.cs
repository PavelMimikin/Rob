using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Utils.Builder.Content.Grass.Scripts.Data;
using Utils.InstancedRendering.Data;

namespace Utils.Grass.Scripts.Editor
{
	[Serializable]
	public class PrototypeSettingsViewDescription
	{
		public PrototypeViewDescription Prototype;

		public List<InstancedPrototypeLodSettings> Lods;

		[SerializeField]
		private bool _overrideDistancesAndLodSwitch;

		[SerializeField]
		private float2 _visibleDistance;

		[SerializeField]
		private float _lodSwitchOffsetDistance;

		public float2 VisibleDistance(PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions)
		{
			return default(float2);
		}

		public float LodSwitchOffsetHalfDistance(PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions)
		{
			return 0f;
		}
	}
}
