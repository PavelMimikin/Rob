using System.Collections.Generic;
using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.UI.Models;
using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Tattoo;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterCharacterCustomizationModelUpdater : IUpdater
	{
		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly TattoosModel _tattoosModel;

		private readonly ICustomizationModel _customizationModel;

		private readonly HashSet<CharacterTabDescription> _visibleMaskTabs;

		public SkinCenterCharacterCustomizationModelUpdater(SkinCenterDialogModel dialogModel, TattoosModel tattoosModel, ICustomizationModel customizationModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateTattoo(TattooDescription tattooDescription, CharacterCustomizationModel characterCustomizationModel)
		{
		}

		private void UpdateMask()
		{
		}

		private bool HasPreviewMask()
		{
			return false;
		}

		private void UpdateBag()
		{
		}
	}
}
