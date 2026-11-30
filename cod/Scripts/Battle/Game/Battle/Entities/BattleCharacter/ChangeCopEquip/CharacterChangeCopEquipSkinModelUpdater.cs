using Core.Updater;
using Game.Global.SkinCenter.Customization.Models;
using Models.Models.CopCustomize;
using Models.References.Cop;

namespace Game.Battle.Entities.BattleCharacter.ChangeCopEquip
{
	public class CharacterChangeCopEquipSkinModelUpdater : IUpdater
	{
		private readonly CharacterCustomizationModel _currentCustomizationModel;

		private readonly CopCustomizeModel _copCustomizeModel;

		private CopCustomizeDescription _copCustomize;

		public CharacterChangeCopEquipSkinModelUpdater(CharacterCustomizationModel currentCustomizationModel, CopCustomizeModel copCustomizeModel)
		{
		}

		public void Update()
		{
		}
	}
}
