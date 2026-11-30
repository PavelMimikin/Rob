using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterCharacterRotationResetOnSexSwitchModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private CharacterSexDescription _wasSex;

		public SkinCenterCharacterRotationResetOnSexSwitchModelUpdater(SkinCenterDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
