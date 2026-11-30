using System;
using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterDitheringModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private SkinCenterTab _lastTab;

		private CharacterSexDescription _lastSex;

		private string _lastPreviewItemId;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		public SkinCenterDitheringModelUpdater(SkinCenterDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateModel(bool force)
		{
		}

		private ValueTuple<bool, bool> GetDitheringEnabled()
		{
			return default(ValueTuple<bool, bool>);
		}

		private ValueTuple<bool, bool> GetDitheringEnabled(SkinCenterTab tab)
		{
			return default(ValueTuple<bool, bool>);
		}
	}
}
