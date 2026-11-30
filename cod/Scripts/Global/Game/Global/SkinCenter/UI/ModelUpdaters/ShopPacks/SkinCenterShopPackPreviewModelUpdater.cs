using Core.Updater;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.References.Character.Customizer;

namespace Game.Global.SkinCenter.UI.ModelUpdaters.ShopPacks
{
	public class SkinCenterShopPackPreviewModelUpdater : IUpdater
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private string _lastPreviewItemId;

		private CharacterSexDescription _lastPreviewSex;

		public SkinCenterShopPackPreviewModelUpdater(SkinCenterDialogModel dialogModel)
		{
		}

		public void Update()
		{
		}
	}
}
