using UnityEngine;

namespace Game.Battle
{
	[DefaultExecutionOrder(900)]
	public class BulletTrailVfxSpawner : MonoBehaviour
	{
		[SerializeField]
		private float _maximumParticleTravelDistance;

		[SerializeField]
		private float _maximumVisibilityDistance;

		[SerializeField]
		private float _particleLifeTime;

		[SerializeField]
		private float _farParticleSpeed;

		[SerializeField]
		private float _farParticlePercent;

		[SerializeField]
		private ParticleSystem _normalParticleSystem;

		[SerializeField]
		private float _farParticlesDistance;

		[SerializeField]
		private ParticleSystem _farParticleSystem;

		[SerializeField]
		private float _extraFarParticlesDistance;

		[SerializeField]
		private ParticleSystem _extraFarParticleSystem;

		private Vector3 _startPosition;

		private Vector3 _endPosition;

		private int _farParticlesCounter;

		private void OnDrawGizmos()
		{
		}

		public void Emit(Vector3 start, Vector3 end, float currentDistance = 0f)
		{
		}

		private void OnDisable()
		{
		}
	}
}
