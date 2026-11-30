using System;
using UnityEngine;

namespace IK
{
	public class AnimatorIKWeightManager : MonoBehaviour, ISetIKWeight
	{
		private struct Entry
		{
			public float LayerWeight;

			public float InLayerWeight;

			public float InLayerStateWeight;

			public int LayerIndex;
		}

		private struct AccumulatedWeight
		{
			public float TotalWeight;

			public float TotalStateWeight;
		}

		private readonly AccumulatedWeight[] _accumulatedWeights;

		private readonly Entry[] _entries;

		private static readonly int[] _buffer;

		public bool TryGetWeight(TargetIK layer, out float weight, out float stateWeightTotal)
		{
			weight = default(float);
			stateWeightTotal = default(float);
			return false;
		}

		void ISetIKWeight.SetWeight(TargetIK layer, float ikWeight, float stateWeight, int layerIndex, float layerWeight)
		{
		}

		private void RecalculateWeightsAcrossLayers(float accumulatedTotalWeight, float accumulatedTotalStateWeight, Entry entry, out float totalWeight, out float totalStateWeight)
		{
			totalWeight = default(float);
			totalStateWeight = default(float);
		}

		private void Update()
		{
		}

		private static Span<int> IndexOf(TargetIK targetIK)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<int>);
		}
	}
}
