using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.AnimationRandomizer
{
	[CreateAssetMenu(menuName = "Animation/Randomizer", fileName = "AnimationRandomizer")]
	public class AnimationRandomizerSettings : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<WeightedIndex> _weightItems;

		private WeightedIndexes _weightedIndexes;

		private Random _random;

		private float _totalWeight;

		public int Randomize()
		{
			return 0;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
