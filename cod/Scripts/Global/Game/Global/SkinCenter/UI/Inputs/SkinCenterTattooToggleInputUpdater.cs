using System;
using Core.Updater;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using UI;

namespace Game.Global.SkinCenter.UI.Inputs
{
	public class SkinCenterTattooToggleInputUpdater : IUpdater
	{
		private readonly GlobalUISoundModel _soundModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ToggleStateView _toggleView;

		private readonly Action<bool> _toggleAction;

		private bool _value;

		public SkinCenterTattooToggleInputUpdater(GlobalUISoundModel soundModel, SkinCenterDialogModel dialogModel, ToggleStateView toggleView, Action<bool> toggleAction)
		{
		}

		public void Update()
		{
		}
	}
}
