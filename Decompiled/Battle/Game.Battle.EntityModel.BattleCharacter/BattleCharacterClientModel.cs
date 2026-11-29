using Game.Battle.Entities.BattleCharacter.Shoot;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterClientModel : CharacterClientModel
{
	public CharacterReceiveDamageFromPlayerModel ReceiveDamageFromPlayerModel { get; }

	public bool IsInstantDead { get; }

	public BattleCharacterClientModel(BattleCharacterModel serverModel)
		: base(null)
	{
	}
}
