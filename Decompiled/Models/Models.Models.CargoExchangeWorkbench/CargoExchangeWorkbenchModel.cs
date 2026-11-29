using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbenchDestroy;
using Models.Models.CargoExchangeWorkbenchInitialize;
using Models.Models.CargoExchangeWorkbenchSlot;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoWorkbench;

namespace Models.Models.CargoExchangeWorkbench;

public class CargoExchangeWorkbenchModel
{
	public PlotBuildingCargoWorkbenchSlotDescription PlotBuildingCargoWorkbenchSlotDescription { get; }

	public CargoExchangeWorkbenchDescription Description { get; }

	public LocationCargoExchangeWorkbenchDescription LocationCargoExchangeWorkbenchDescription { get; }

	public CargoExchangeWorkbenchInitializeModel InitializeModel { get; }

	public CargoExchangeWorkbenchDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public ReadOnly.Dictionary<CargoExchangeWorkbenchSlotDescription, CargoExchangeWorkbenchSlotModel> Slots { get; }

	public ReadOnly.Dictionary<CargoExchangeWorkbenchSpeedupUpgradeSlotDescription, IPrimitiveModel<CargoExchangeWorkbenchSpeedupUpgradeDescription>> SpeedupUpgradeSlotModels { get; }

	public ReadOnly.Dictionary<CargoExchangeWorkbenchAdditionalSlotUpgradeSlotDescription, IPrimitiveModel<CargoExchangeWorkbenchAdditionalSlotUpgradeDescription>> AdditionalSlotUpgradeSlotModels { get; }

	public CargoExchangeWorkbenchModel(PlotBuildingCargoWorkbenchSlotDescription slot, CargoExchangeWorkbenchDescription description, LocationCargoExchangeWorkbenchDescription locationDescription, CargoExchangeWorkbenchData data)
	{
	}

	public bool TryGetEmptySlot(out CargoExchangeWorkbenchSlotModel slotModel)
	{
		slotModel = null;
		return false;
	}

	private bool IsSlotAvailable(CargoExchangeWorkbenchSlotModel slotModel)
	{
		return false;
	}
}
