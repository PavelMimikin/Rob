using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Inventory;
using Models.References.Roulette;

namespace Models.Messages.Roulette
{
	public class TakeRouletteRewardMessage : Message
	{
		private readonly BattleEntityIdData _entityId;

		private readonly IPrimitiveData<RouletteChipDescription> _chipDescription;

		private readonly IPrimitiveData<int> _amount;

		private readonly IPrimitiveData<InventorySlotDescription> _slot;

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public RouletteChipDescription ChipDescription
		{
			get
			{
				return null;
			}
		}

		public int Amount
		{
			get
			{
				return 0;
			}
		}

		public InventorySlotDescription Slot
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public TakeRouletteRewardMessage(int entityId, RouletteChipDescription chipDescription, int amount, InventorySlotDescription slot)
		{
		}

		public TakeRouletteRewardMessage()
		{
		}
	}
}
