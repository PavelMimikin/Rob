using Models.Models.DefenseBlock;
using Models.Models.PrimitiveModel;
using Models.References.Collection;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CollectionTableUpgradeBuilderSlotModel : BuilderSlotModel
	{
		private readonly CollectionTableUpgradeSlotDescription _slotDescription;

		private readonly IPrimitiveModel<bool> _model;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CollectionTableUpgradeBuilderSlotModel(int entityId, CollectionTableUpgradeSlotDescription slotDescription, IPrimitiveModel<bool> model, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription)
			: base(0, null)
		{
		}

		public override bool CheckType(InventoryItemDescription itemDescription)
		{
			return false;
		}

		public override bool CheckCooldown(long now)
		{
			return false;
		}

		public override bool IsBlockedByBreachedObjects(long now)
		{
			return false;
		}

		public override bool IsBlockedByLootObjects(long now)
		{
			return false;
		}

		public override bool CheckShowModalOnMove(long now)
		{
			return false;
		}

		public override bool IsBlockedByRaidLock(long now)
		{
			return false;
		}
	}
}
