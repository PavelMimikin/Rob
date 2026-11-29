using System.Collections.Generic;
using Models.Data.Settlement;
using Models.Models.PlotOutbuildingSlot;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Models.SettlementPlotBaseModel;

public abstract class SettlementPlotBaseModel : ISettlementPlotBaseModel
{
	public IPrimitiveModel<MainBuildingDescription> MainBuildingSlot { get; }

	public IPrimitiveModel<CompoundWallDescription> CompoundWallSlot { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> OutbuildingSlots { get; }

	public IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> KinematicsInteractIgnoreRigidBodies { get; }

	protected SettlementPlotBaseModel(SettlementPlotCommonPartData commonPartData, SettlementPlotClientPartData clientPartData)
	{
	}
}
