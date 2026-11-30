using System.Collections.Generic;
using Models.Models.BattleCharacterSlots;
using Models.Models.CharacterSlotsModel;
using Models.References;

namespace Models.Models.OccupiedCharacterSlots
{
	public class OccupiedCharacterSlotsModel : ICharacterSlotsModel
	{
		private readonly BattleCharacterSlotsModel _battleCharacterSlotsModel;

		private readonly Dictionary<int, BattleCharacterSlotModel> _slotByEntityId;

		private readonly Dictionary<long, BattleCharacterSlotModel> _slotByPublicId;

		public int Count { get; private set; }

		public OccupiedCharacterSlotsModel(BattleCharacterSlotsModel battleCharacterSlotsModel)
		{
		}

		public BattleCharacterSlotModel Occupy(BattleCharacterSlotDescription slot, int entityId, long publicId)
		{
			return null;
		}

		public BattleCharacterSlotDescription Release(int entityId)
		{
			return null;
		}

		public bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model)
		{
			model = null;
			return false;
		}

		public bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model)
		{
			model = null;
			return false;
		}

		public bool TryGetPublicIdByEntityId(int entityId, out long publicId)
		{
			publicId = default(long);
			return false;
		}

		public bool TryGetEntityIdByPublicId(long publicId, out int entityId)
		{
			entityId = default(int);
			return false;
		}
	}
}
