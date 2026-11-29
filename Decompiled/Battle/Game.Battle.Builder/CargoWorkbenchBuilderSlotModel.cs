using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.DefenseBlock;
using Models.Models.ExpiringResource;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Inventory;

namespace Game.Battle.Builder;

public class CargoWorkbenchBuilderSlotModel : BuilderSlotModel
{
	private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription;

	private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> _cargoOpenWorkbenchesModel;

	private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _cargoExchangeWorkbenchesModel;

	private readonly CargoWorkbenchTypeDescription _typeDescription;

	private readonly DefenseBlockPublicModel _defenseBlockPublicModel;

	private readonly ExpiringResourceModel _changeFurnitureExpiringResource;

	public override InventoryItemDescription InventoryItemDescription => null;

	public bool IsCargoOpenWorkbench => false;

	public bool IsCargoExchangeWorkbench => false;

	public CargoOpenWorkbenchModel CargoOpenWorkbenchModel => null;

	public CargoExchangeWorkbenchModel CargoExchangeWorkbenchModel => null;

	public CargoWorkbenchBuilderSlotModel(PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, int entityId, CargoWorkbenchTypeDescription typeDescription, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, DefenseBlockPublicModel defenseBlockPublicModel, ExpiringResourceModel changeFurnitureExpiringResource, BuilderSlotViewDescription slotViewDescription)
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
