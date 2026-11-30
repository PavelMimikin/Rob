using ClientCore.Utils;
using Models.Models.BattleCharacterSlots;

namespace ClientCore.CharacterSlotsModel
{
	public class CharacterSlotsModelUpdater : IClientUpdater
	{
		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		public CharacterSlotsModelUpdater(BattleCharacterSlotsModel battleCharacterSlotsModel, ClientCharacterSlotsModel characterSlotsModel)
		{
		}

		public void Update()
		{
		}
	}
}
