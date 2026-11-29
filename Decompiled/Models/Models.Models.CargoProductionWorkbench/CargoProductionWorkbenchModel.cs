using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbenchDestroy;
using Models.Models.CargoProductionWorkbenchInitialize;
using Models.Models.CargoProductionWorkbenchResultCargoSlot;
using Models.Models.CargoProductionWorkbenchUpgrades;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.CargoProductionWorkbench;

public class CargoProductionWorkbenchModel
{
	public int Id => 0;

	public CargoProductionWorkbenchSlotDescription SlotDescription { get; }

	public CargoProductionWorkbenchDescription Description { get; }

	public LocationCargoProductionWorkbenchDescription LocationDescription { get; }

	public CargoProductionWorkbenchInitializeModel InitializeModel { get; }

	public CargoProductionWorkbenchDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public IPrimitiveModel<CargoProductionWorkbenchRecipeDescription> Recipe { get; }

	public IPrimitiveModel<long> EndTs { get; }

	public IPrimitiveModel<int> ResultCountLeft { get; }

	public CargoProductionWorkbenchUpgradesModel Upgrades { get; }

	public ReadOnly.Dictionary<CargoProductionWorkbenchResultCargoSlotDescription, CargoProductionWorkbenchResultCargoSlotModel> ResultCargoSlots { get; }

	public CargoProductionWorkbenchModel(CargoProductionWorkbenchSlotDescription slot, CargoProductionWorkbenchDescription description, LocationCargoProductionWorkbenchDescription locationDescription, CargoProductionWorkbenchData data)
	{
	}
}
