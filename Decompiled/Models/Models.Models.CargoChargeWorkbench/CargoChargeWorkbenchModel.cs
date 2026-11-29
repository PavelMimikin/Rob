using System.Collections.Generic;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbenchDestroy;
using Models.Models.CargoChargeWorkbenchInitialize;
using Models.Models.CargoChargeWorkbenchUpgrades;
using Models.Models.CargoInventory;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References;
using Models.References.CargoChargeWorkbench;

namespace Models.Models.CargoChargeWorkbench;

public class CargoChargeWorkbenchModel
{
	public PlotBuildingCargoChargeWorkbenchSlotDescription PlotBuildingCargoChargeWorkbenchSlotDescription { get; }

	public CargoChargeWorkbenchDescription Description { get; }

	public LocationCargoChargeWorkbenchDescription LocationCargoChargeWorkbenchDescription { get; }

	public CargoChargeWorkbenchInitializeModel InitializeModel { get; }

	public CargoChargeWorkbenchDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public CargoInventoryModel CargoInventoryModel { get; }

	public IPrimitiveModel<long> LastUpdateTsModel { get; }

	public CargoChargeWorkbenchUpgradesModel Upgrades { get; }

	public CargoChargeWorkbenchModel(PlotSlotDescription plotSlotDescription, PlotBuildingCargoChargeWorkbenchSlotDescription slot, CargoChargeWorkbenchDescription description, LocationCargoChargeWorkbenchDescription locationDescription, CargoChargeWorkbenchData data)
	{
	}
}
