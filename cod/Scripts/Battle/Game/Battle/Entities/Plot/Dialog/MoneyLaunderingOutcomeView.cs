using System;
using UI;
using UnityEngine;

namespace Game.Battle.Entities.Plot.Dialog
{
	[Serializable]
	public class MoneyLaunderingOutcomeView
	{
		[SerializeField]
		private GameObject _effectButtonContainer;

		[SerializeField]
		private Animation _effectButton;

		private bool? _isAnimationActive;

		[field: SerializeField]
		public CompositeButtonView ClaimButton { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> LaunderedMoneyLabel { get; private set; }

		public void SetVisibleEffectButton(bool value)
		{
		}
	}
}
