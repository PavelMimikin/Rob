using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.Models.PrimitiveModel;
using Models.References.FirstAidCabinet;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class FirstAidCabinetBuilderSlotModel : BuilderSlotModel
	{
		private readonly IPrimitiveModel<FirstAidCabinetDescription> _model;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly ExpiringResourceModel _changeFurnitureExpiringResource;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public FirstAidCabinetBuilderSlotModel(int entityId, IPrimitiveModel<FirstAidCabinetDescription> model, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription)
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
