using Core;
using UI;
using UnityEngine;

namespace Game.Battle.ParticleEffect
{
	public class ParticleEffectViewDescriptions : ViewDescriptions<ParticleEffectDescription, ParticleEffectViewDescription>
	{
		[TimestampToDateTime]
		public int HidingTime;

		[field: SerializeField]
		public int CellSize { get; private set; }

		[field: SerializeField]
		public int Radius { get; private set; }
	}
}
