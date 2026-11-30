using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.Models.PrimitiveModel;
using Models.Models.StorageBox;
using Models.References.Inventory;
using Models.References.Storage;

namespace Game.Battle.Builder
{
	public class StorageBuilderSlotModel : BuilderSlotModel
	{
		private readonly IPrimitiveModel<StorageDescription> _model;

		private readonly StorageBoxModel _storageBoxModel;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		private readonly ExpiringResourceModel _changeFurnitureExpiringResource;

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public StorageBuilderSlotModel(int entityId, IPrimitiveModel<StorageDescription> model, StorageBoxModel storageBoxModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription builderSlotViewDescription)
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
