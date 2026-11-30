using System.Runtime.CompilerServices;
using ClientCore.CharacterSlotsModel;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterSlots;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterEntityModel : EntityModel
	{
		private readonly ClientCharacterSlotsModel _slots;

		[CompilerGenerated]
		private readonly BattleCharacterClientModel _003CClientModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterModel _003CSimulatedModel_003Ek__BackingField;

		public BattleCharacterClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public BattleCharacterModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public BattleCharacterModel SimulatedModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSimulatedModel_003Ek__BackingField;
			}
		}

		public BattleCharacterSlotModel BattleCharacterSlotModel
		{
			get
			{
				return null;
			}
		}

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public BattleCharacterEntityModel(int id, BattleCharacterModel serverModel, BattleCharacterModel simulatedModel, ClientCharacterSlotsModel slots)
			: base(0)
		{
		}
	}
}
