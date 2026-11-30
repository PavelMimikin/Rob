using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.UI.Views;
using Models.References.Character.Customizer;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterGenderToggleSwitchViewUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterGenderToggleSwitchView _view;

		private bool _isActive;

		private bool _isInited;

		public SkinCenterGenderToggleSwitchViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterGenderToggleSwitchView view)
		{
		}

		public void Update()
		{
		}

		private void SetStateNoAnim()
		{
		}

		private bool GetIsActive()
		{
			return false;
		}

		private CharacterSexDescription GetSex()
		{
			return null;
		}

		private int GetState()
		{
			return 0;
		}
	}
}
