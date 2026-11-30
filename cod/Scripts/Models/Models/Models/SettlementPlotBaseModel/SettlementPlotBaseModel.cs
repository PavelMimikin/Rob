using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement;
using Models.Models.PlotOutbuildingSlot;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Plot;

namespace Models.Models.SettlementPlotBaseModel
{
	public abstract class SettlementPlotBaseModel : ISettlementPlotBaseModel
	{
		[CompilerGenerated]
		private readonly IPrimitiveModel<MainBuildingDescription> _003CMainBuildingSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CompoundWallDescription> _003CCompoundWallSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> _003COutbuildingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> _003CKinematicsInteractIgnoreRigidBodies_003Ek__BackingField;

		public IPrimitiveModel<MainBuildingDescription> MainBuildingSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingSlot_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CompoundWallDescription> CompoundWallSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallSlot_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, PlotOutbuildingSlotModel> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlotKinematicObjectsControllerSlotDescription, HashSet<PhysicsBodyId>> KinematicsInteractIgnoreRigidBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicsInteractIgnoreRigidBodies_003Ek__BackingField;
			}
		}

		protected SettlementPlotBaseModel(SettlementPlotCommonPartData commonPartData, SettlementPlotClientPartData clientPartData)
		{
		}
	}
}
