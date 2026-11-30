using UnityEngine;

namespace Game.Battle.Entities.Grenade.Views
{
	public class AerosolGrenadeVfxView : MonoBehaviour
	{
		[field: SerializeField]
		public ParticleSystem MainParticleSystem { get; private set; }

		[field: SerializeField]
		public ParticleSystem SmokeParticleSubsystem { get; private set; }

		[field: SerializeField]
		public float SmokeParticleBaseRadius { get; private set; }

		[field: SerializeField]
		public Transform Transform { get; private set; }
	}
}
