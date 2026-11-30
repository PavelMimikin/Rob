using Core;
using Core.Updater;
using Game.Common;
using Game.Global.SkinCenter.Scene;
using Game.Global.UI.SkinCenter;
using UnityEngine;

namespace Game.Global.CharacterCustomization
{
	public class CharacterCustomizationSceneUpdater : IUpdater
	{
		private readonly IUpdater _modelUpdater;

		private readonly IUpdater _updater;

		public CharacterCustomizationSceneUpdater(SkinCenterDialogModel dialogModel, SkinCenterSceneView skinCenterView, GameObject soundEmitter, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, GlobalModel globalModel)
		{
		}

		public void Update()
		{
		}
	}
}
