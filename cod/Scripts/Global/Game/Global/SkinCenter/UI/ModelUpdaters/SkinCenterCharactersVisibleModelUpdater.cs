using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterCharactersVisibleModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly CharacterTemporaryModel _character;

		public SkinCenterCharactersVisibleModelUpdater(SkinCenterDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}

		private bool IsCharacterVisible(SkinCenterTab tab)
		{
			return false;
		}
	}
}
