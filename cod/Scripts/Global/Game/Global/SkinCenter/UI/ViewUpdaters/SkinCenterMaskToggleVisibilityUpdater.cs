using Core.Updater;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using Models.Models.CustomizationModel;
using UI;
using UnityEngine;

namespace Game.Global.SkinCenter.UI.ViewUpdaters
{
	public class SkinCenterMaskToggleVisibilityUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly ToggleStateView _view;

		private readonly ICustomizationModel _customizationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly GameObject _viewObject;

		private bool _isShowMaskEnabled;

		private bool _isVisible;

		public SkinCenterMaskToggleVisibilityUpdater(SkinCenterDialogModel dialogModel, ToggleStateView view, ICustomizationModel customizationModel, GlobalUISoundModel uiSoundModel)
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
