using System.Collections.Generic;
using Content.Disposable;
using UnityEngine;

namespace Game.Battle
{
	public class ParticleRecyclerModel
	{
		private readonly float _maxSize;

		private readonly float _minProbability;

		private readonly float _maxProbability;

		private readonly float _minProbabilityPlayer;

		private readonly float _maxProbabilityPlayer;

		public readonly Queue<IDisposableContent<ParticleSystem>> PlayedParticles;

		public float Probability
		{
			get
			{
				return 0f;
			}
		}

		public float ProbabilityPlayer
		{
			get
			{
				return 0f;
			}
		}

		public ParticleRecyclerModel(float maxSize, float minProbability, float maxProbability, float minProbabilityPlayer, float maxProbabilityPlayer)
		{
		}

		private float GetProbability(float minBoundary, float maxBoundary)
		{
			return 0f;
		}
	}
}
