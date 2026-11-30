using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Models.Models.CustomizationModel;
using Models.References.Tattoo;

namespace Game.Global.SkinCenter.Customization
{
	public class CharacterTattooCustomizationModelUpdater : IUpdater
	{
		private readonly ICustomizationModel _customizationModel;

		private readonly CharacterCustomizationModel _characterCustomizationModel;

		private TattooDescription _tattooDescription;

		private int _tattooGradeIndex;

		public CharacterTattooCustomizationModelUpdater(ICustomizationModel customizationModel, CharacterCustomizationModel characterCustomizationModel)
		{
		}

		public void Update()
		{
		}
	}
}
