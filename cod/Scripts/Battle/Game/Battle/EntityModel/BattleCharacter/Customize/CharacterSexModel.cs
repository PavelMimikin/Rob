using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;

namespace Game.Battle.EntityModel.BattleCharacter.Customize
{
	public class CharacterSexModel
	{
		private readonly ICustomizationModel _customizationModel;

		public CharacterSexDescription Sex
		{
			get
			{
				return null;
			}
		}

		public CharacterSexModel(ICustomizationModel customizationModel)
		{
		}
	}
}
