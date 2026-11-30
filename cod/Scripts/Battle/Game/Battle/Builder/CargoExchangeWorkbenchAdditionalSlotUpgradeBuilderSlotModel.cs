using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.DefenseBlock;
using Models.Models.PrimitiveModel;
using Models.References.CargoExchangeWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder
{
	public class CargoExchangeWorkbenchAdditionalSlotUpgradeBuilderSlotModel : BuilderSlotModel
	{
		private readonly IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> _model;

		private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

		[CompilerGenerated]
		private readonly IReadOnlyList<CargoExchangeWorkbenchSlotModel> _003CCargoSlotModels_003Ek__BackingField;

		public IReadOnlyList<CargoExchangeWorkbenchSlotModel> CargoSlotModels
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoSlotModels_003Ek__BackingField;
			}
		}

		public override InventoryItemDescription InventoryItemDescription
		{
			get
			{
				return null;
			}
		}

		public CargoExchangeWorkbenchAdditionalSlotUpgradeBuilderSlotModel(int entityId, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription> model, DefenseBlockPublicModel defenseBlockPublicModel, IReadOnlyList<CargoExchangeWorkbenchSlotModel> cargoSlotModels, BuilderSlotViewDescription builderSlotViewDescription)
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
