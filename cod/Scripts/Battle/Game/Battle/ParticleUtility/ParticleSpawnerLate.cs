using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.ParticleUtility
{
	public class ParticleSpawnerLate : MonoBehaviour
	{
		[Flags]
		public enum Modification
		{
			None = 0,
			RandomForwardVelocity = 1,
			Burst0 = 2
		}

		private readonly Dictionary<ParticleSystem, float> _playingParticles;

		private readonly HashSet<ParticleSystem> _stoppingParticles;

		private readonly List<ValueTuple<ParticleSystem, Transform, Modification>> _lateEmitted;

		public void Play(ParticleSystem particleSystem)
		{
		}

		public void Stop(ParticleSystem particleSystem)
		{
		}

		public void Emit(ParticleSystem particleSystem, Transform parent, Modification modification = Modification.None)
		{
		}

		public void CancelEmits(ParticleSystem particleSystem)
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDisable()
		{
		}
	}
}
