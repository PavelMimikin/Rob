using System.Runtime.CompilerServices;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Models.Models.BattleCharacter;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterClientModel : CharacterClientModel
	{
		[CompilerGenerated]
		private readonly CharacterReceiveDamageFromPlayerModel _003CReceiveDamageFromPlayerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsInstantDead_003Ek__BackingField;

		public CharacterReceiveDamageFromPlayerModel ReceiveDamageFromPlayerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CReceiveDamageFromPlayerModel_003Ek__BackingField;
			}
		}

		public bool IsInstantDead
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInstantDead_003Ek__BackingField;
			}
		}

		public BattleCharacterClientModel(BattleCharacterModel serverModel)
			: base(null)
		{
		}
	}
}
