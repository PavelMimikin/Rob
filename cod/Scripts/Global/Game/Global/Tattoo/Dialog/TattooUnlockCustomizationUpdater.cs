using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.Customization.Models;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockCustomizationUpdater : IUpdater
	{
		private readonly TattooUnlockDialogModel _dialogModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly CharacterCustomizationModel _customizationModel;

		private readonly TattooUnlockCustomizationModel _customizationTempModel;

		private readonly List<IUpdater> _updaters;

		private TattooUnlockDialogModel.TattooUnlockDialogState _lastState;

		public TattooUnlockCustomizationUpdater(TattooUnlockDialogModel dialogModel, GlobalScreenContent globalScreenContent, TattooUnlockSceneView tattooUnlockSceneView, SkinCenterModel skinCenterModel, ScopesLoadingModel scopesLoadingModel, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateCustomization()
		{
		}
	}
}
