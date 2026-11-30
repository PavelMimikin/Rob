using Core;
using Game.Battle.ParticleEffect;
using UnityEngine;

namespace Game.Locations
{
	public class ParticleEffectView : MonoBehaviour
	{
		[field: SerializeField]
		public IdentifiedProperty<ParticleEffectDescription> EffectType { get; private set; }

		[field: SerializeField]
		public bool UseOrientation { get; private set; }
	}
}
