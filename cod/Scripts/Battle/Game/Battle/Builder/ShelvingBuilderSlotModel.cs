using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.Models.PrimitiveModel;
using Models.Models.Shelving;
using Models.References.Inventory;
using Models.References.Shelving;

namespace Game.Battle.Builder
{
	public class ShelvingBuilderSlotModel : BuilderSlotModel
	{
		private readonly IPrimitiveModel<ShelvingDescription> _model;

		private readonly ShelvingModel _shelvingModel;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly ExpiringResourceModel _changeFurnitureExpiringResource;

		public ShelvingModel ShelvingModel
		{
			get
			{
				return null;
			}
		}

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public ShelvingBuilderSlotModel(int entityId, IPrimitiveModel<ShelvingDescription> model, ShelvingModel shelvingModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription)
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
