using Models.Models.DefenseBlock;
using Models.Models.PrimitiveModel;
using Models.References.Inventory;
using Models.References.MoneyWorkbench;

namespace Game.Battle.Builder
{
	public class MoneyWorkbenchUpgradeSpeedupBuilderSlotModel : BuilderSlotModel
	{
		private readonly IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> _model;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public MoneyWorkbenchUpgradeSpeedupBuilderSlotModel(int entityId, IPrimitiveModel<MoneyWorkbenchSpeedupUpgradeDescription> model, DefenseBlockPublicModel defenseBlockPublicModel, BuilderSlotViewDescription builderSlotViewDescription)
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
