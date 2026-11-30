using System;
using Core.Updater;
using Game.Global.CustomizeScene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterShadowModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly ShadowModel _shadowModel;

		private SkinCenterTab _lastTab;

		private CharacterSexDescription _lastSex;

		private string _lastPreviewItemId;

		public SkinCenterShadowModelUpdater(SkinCenterDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}

		private ValueTuple<bool, bool> GetShadowEnabled()
		{
			return default(ValueTuple<bool, bool>);
		}

		private ValueTuple<bool, bool> GetShadowEnabled(SkinCenterTab tab)
		{
			return default(ValueTuple<bool, bool>);
		}
	}
}
