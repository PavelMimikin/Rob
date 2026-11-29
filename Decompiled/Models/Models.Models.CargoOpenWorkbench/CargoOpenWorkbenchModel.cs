using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbenchDestroy;
using Models.Models.CargoOpenWorkbenchInitialize;
using Models.Models.CargoOpenWorkbenchSlot;
using Models.Models.CargoOpenWorkbenchUpgrades;
using Models.Physics.PhysicsBodies;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;

namespace Models.Models.CargoOpenWorkbench;

public class CargoOpenWorkbenchModel
{
	public PlotBuildingCargoWorkbenchSlotDescription PlotBuildingCargoWorkbenchSlotDescription { get; }

	public CargoOpenWorkbenchDescription Description { get; }

	public LocationCargoOpenWorkbenchDescription LocationCargoOpenWorkbenchDescription { get; }

	public ReadOnly.Dictionary<CargoOpenWorkbenchSlotDescription, CargoOpenWorkbenchSlotModel> Slots { get; }

	public CargoOpenWorkbenchInitializeModel InitializeModel { get; }

	public CargoOpenWorkbenchDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public CargoOpenWorkbenchUpgradesModel UpgradesModel { get; }

	public CargoOpenWorkbenchModel(PlotBuildingCargoWorkbenchSlotDescription slot, CargoOpenWorkbenchDescription description, LocationCargoOpenWorkbenchDescription locationDescription, CargoOpenWorkbenchData data)
	{
	}

	public bool TryGetEmptySlot(out CargoOpenWorkbenchSlotModel slotModel)
	{
		slotModel = null;
		return false;
	}

	private bool IsSlotAvailable(CargoOpenWorkbenchSlotDescription slot)
	{
		return false;
	}
}
