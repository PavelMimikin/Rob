using ClientCore.CharacterSlotsModel;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterSlots;

namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterEntityModel : EntityModel
{
	private readonly ClientCharacterSlotsModel _slots;

	public BattleCharacterClientModel ClientModel { get; }

	public BattleCharacterModel ServerModel { get; }

	public BattleCharacterModel SimulatedModel { get; }

	public BattleCharacterSlotModel BattleCharacterSlotModel => null;

	public long PublicId => 0L;

	public BattleCharacterEntityModel(int id, BattleCharacterModel serverModel, BattleCharacterModel simulatedModel, ClientCharacterSlotsModel slots)
		: base(0)
	{
	}
}
