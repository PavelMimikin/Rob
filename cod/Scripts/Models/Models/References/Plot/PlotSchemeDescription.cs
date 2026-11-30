using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Location;

namespace Models.References.Plot
{
	public class PlotSchemeDescription : Identified
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CWallObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoxColliderDescription _003CBlockingCollider_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint _003CEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CCharacterPlotTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CVehiclePlotTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CCharacterBuilderTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CVehicleBuilderTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CVehicleSlotsVehicleTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CRentSignPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CRentMarkerPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBuilderConstructionSlotsPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotConstructionSlotDescription _003CMainBuildingSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotConstructionSlotDescription _003CCompoundWallSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> _003COutbuildingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CMainBuildingLootPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CCompoundWallLootPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> _003COutbuildingLootPositions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<Vector3> _003CMainBuildingLootTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> _003COutbuildingLootTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersDescription _003CArchitectTableColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CArchitectTableObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CArchitectTableInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CEmptySpotPlotLootPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003COccupiedSpotPlotLootPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDiagonalSizeXZ_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlotSchemeDescription _003CSettlementPlotScheme3_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Obbs
		{
			[CompilerGenerated]
			get
			{
				return _003CObbs_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> WallObbs
		{
			[CompilerGenerated]
			get
			{
				return _003CWallObbs_003Ek__BackingField;
			}
		}

		public BoxColliderDescription BlockingCollider
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingCollider_003Ek__BackingField;
			}
		}

		public OrientedPoint Enter
		{
			[CompilerGenerated]
			get
			{
				return _003CEnter_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OrientedPoint> CharacterPlotTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterPlotTeleportOutPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OrientedPoint> VehiclePlotTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CVehiclePlotTeleportOutPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OrientedPoint> CharacterBuilderTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterBuilderTeleportOutPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OrientedPoint> VehicleBuilderTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleBuilderTeleportOutPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OrientedPoint> VehicleSlotsVehicleTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSlotsVehicleTeleportOutPoints_003Ek__BackingField;
			}
		}

		public Vector3 RentSignPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CRentSignPosition_003Ek__BackingField;
			}
		}

		public Vector3 RentMarkerPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CRentMarkerPosition_003Ek__BackingField;
			}
		}

		public Vector3 BuilderConstructionSlotsPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderConstructionSlotsPosition_003Ek__BackingField;
			}
		}

		public PlotConstructionSlotDescription MainBuildingSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingSlot_003Ek__BackingField;
			}
		}

		public PlotConstructionSlotDescription CompoundWallSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallSlot_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}

		public Vector3 MainBuildingLootPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingLootPosition_003Ek__BackingField;
			}
		}

		public Vector3 CompoundWallLootPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallLootPosition_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> OutbuildingLootPositions
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingLootPositions_003Ek__BackingField;
			}
		}

		public IReadOnlyList<Vector3> MainBuildingLootTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingLootTeleportOutPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> OutbuildingLootTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingLootTeleportOutPoints_003Ek__BackingField;
			}
		}

		public CollidersDescription ArchitectTableColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CArchitectTableColliders_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> ArchitectTableObbs
		{
			[CompilerGenerated]
			get
			{
				return _003CArchitectTableObbs_003Ek__BackingField;
			}
		}

		public InteractDescription ArchitectTableInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CArchitectTableInteractDescription_003Ek__BackingField;
			}
		}

		public Vector3 EmptySpotPlotLootPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CEmptySpotPlotLootPosition_003Ek__BackingField;
			}
		}

		public Vector3 OccupiedSpotPlotLootPosition
		{
			[CompilerGenerated]
			get
			{
				return _003COccupiedSpotPlotLootPosition_003Ek__BackingField;
			}
		}

		public float DiagonalSizeXZ
		{
			[CompilerGenerated]
			get
			{
				return _003CDiagonalSizeXZ_003Ek__BackingField;
			}
		}

		public static PlotSchemeDescription SettlementPlotScheme3
		{
			[CompilerGenerated]
			get
			{
				return _003CSettlementPlotScheme3_003Ek__BackingField;
			}
		}

		private PlotSchemeDescription(string id, IReadOnlyList<OBB> obbs, IReadOnlyList<OBB> wallObbs, OrientedPoint enter, IReadOnlyList<OrientedPoint> characterPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> vehiclePlotTeleportOutPoints, IReadOnlyList<OrientedPoint> characterBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleSlotsVehicleTeleportOutPoints, PlotConstructionSlotDescription mainBuildingSlot, PlotConstructionSlotDescription compoundWallSlot, IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> outbuildingSlots, Vector3 rentSignPosition, Vector3 rentMarkerPosition, Vector3 builderConstructionSlotsPosition, Vector3 mainBuildingLootPosition, Vector3 compoundWallLootPosition, IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> outbuildingLootPositions, IReadOnlyList<Vector3> mainBuildingLootTeleportOutPoints, IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> outbuildingLootTeleportOutPoints, CollidersDescription architectTableColliders, IReadOnlyList<OBB> architectTableObbs, InteractDescription architectTableInteractDescription, CollidersDescription colliders, Vector3 emptySpotPlotLootPosition, Vector3 occupiedSpotPlotLootPosition)
			: base(null)
		{
		}
	}
}
