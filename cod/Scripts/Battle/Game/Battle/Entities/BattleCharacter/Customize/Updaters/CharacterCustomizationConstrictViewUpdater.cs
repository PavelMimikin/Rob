using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Game.Global.SkinCenter.Customization.Views;

namespace Game.Battle.Entities.BattleCharacter.Customize.Updaters
{
	public class CharacterCustomizationConstrictViewUpdater : IUpdater
	{
		private readonly CharacterCustomizationModel _characterCustomizationModel;

		private readonly CharacterCustomizationView _customizationView;

		public CharacterCustomizationConstrictViewUpdater(CharacterCustomizationModel characterCustomizationModel, CharacterCustomizationView customizationView)
		{
		}

		public void Update()
		{
		}
	}
}
