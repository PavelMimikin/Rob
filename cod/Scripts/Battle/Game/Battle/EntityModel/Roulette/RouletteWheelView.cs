using System;
using System.Collections.Generic;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteWheelView : MonoBehaviour
	{
		private readonly int _trigger;

		private readonly int _randomIndex;

		[SerializeField]
		private Animator _wheelAnimator;

		[SerializeField]
		private List<int> _wheelNumbers;

		public Action<string> SoundEventPosted;

		private float _fromShift;

		private float _toShift;

		private float _lastShift;

		[field: SerializeField]
		[field: Range(0f, 1f)]
		[field: TooltipIcon("Смещение шарика к выигрышному числу в диапазоне [0, 1]", null)]
		public float BallNormalizedShift { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Контейнер с шариком для программного поворота в сторону выигрышного числа", null)]
		private Transform BallContainerForShift { get; set; }

		[field: SerializeField]
		public int AnimationsCount { get; private set; }

		private void Update()
		{
		}

		public void RollWheel(int winningNumber, int animationIndex)
		{
		}
	}
}
