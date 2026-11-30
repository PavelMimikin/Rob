using System.Collections.Generic;
using Models.Models.PlotOutbuildingSlot;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Models.SettlementPlotBaseModel
{
	public interface ISettlementPlotBaseModel
	{
		IPrimitiveModel<MainBuildingDescription> MainBuildingSlot { get; }

		IPrimitiveModel<CompoundWallDescription> CompoundWallSlot { get; }

		IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> OutbuildingSlots { get; }

		IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> KinematicsInteractIgnoreRigidBodies { get; }
	}
}
