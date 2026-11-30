using System;
using Core.Updater;
using Game.Shared.Models;
using UI;

namespace Game.Global.Reputation
{
	public class ReputationClothesToggleInputUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _soundModel;

		private readonly ToggleStateView _toggleView;

		private readonly Action<bool> _toggleAction;

		private bool _value;

		public ReputationClothesToggleInputUpdater(GlobalUISoundModel soundModel, ToggleStateView toggleView, Action<bool> toggleAction)
		{
		}

		public void Update()
		{
		}
	}
}
