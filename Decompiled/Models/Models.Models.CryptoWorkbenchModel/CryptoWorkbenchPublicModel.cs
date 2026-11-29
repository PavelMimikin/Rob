using System.Collections.Generic;
using Models.Data.Settlement.CryptoWorkbench;
using Models.Models.CryptoWorkbenchDestroy;
using Models.Models.CryptoWorkbenchInitialize;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.CryptoFarm;

namespace Models.Models.CryptoWorkbenchModel;

public class CryptoWorkbenchPublicModel
{
	public PlotBuildingCryptoWorkbenchSlotDescription PlotBuildingCryptoWorkbenchSlotDescription { get; }

	public CryptoWorkbenchDescription Description { get; }

	public IPrimitiveModel<bool> IsActive { get; }

	public IPrimitiveModel<bool> IsSlotsEmpty { get; }

	public LocationCryptoWorkbenchDescription LocationCryptoWorkbenchDescription { get; }

	public CryptoWorkbenchInitializeModel InitializeModel { get; }

	public CryptoWorkbenchDestroyModel DestroyModel { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public CryptoWorkbenchPublicModel(PlotBuildingCryptoWorkbenchSlotDescription slot, CryptoWorkbenchDescription description, LocationCryptoWorkbenchDescription locationDescription, CryptoWorkbenchPublicData data)
	{
	}
}
