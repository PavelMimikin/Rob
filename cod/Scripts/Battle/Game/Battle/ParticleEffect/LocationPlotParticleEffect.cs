using System;
using System.Collections.Generic;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.ParticleEffect
{
	[Serializable]
	public class LocationPlotParticleEffect
	{
		[field: SerializeField]
		public ParticleEffectView View { get; private set; }

		[field: SerializeField]
		public List<int> PresetsIndex { get; private set; }

		[field: SerializeField]
		public int SpotIndex { get; private set; }

		public LocationPlotParticleEffect()
		{
		}

		public LocationPlotParticleEffect(ParticleEffectView view, List<int> presetsIndex, int spotIndex)
		{
		}
	}
}
