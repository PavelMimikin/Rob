using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.BuildingLoot;
using Models.References.Location;

namespace Models.References.Plot
{
	public class PlotDescription
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly AABB _003CAabb_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OrientedPoint _003CEnter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CCharacterPlotTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CVehiclePlotTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<Vector3> _003CLootPlotTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CCharacterBuilderTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CVehicleBuilderTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OrientedPoint> _003CVehicleSlotsVehicleTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CRentSignPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBuilderConstructionSlotsPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPlotConstructionSlotDescription _003CMainBuildingSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MainBuildingEntityIds _003CMainBuildingEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationPlotConstructionSlotDescription _003CCompoundWallSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundWallEntityIds _003CCompoundWallEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> _003COutbuildingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingEntityIds> _003COutbuildingEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationBuildingLootDescription _003CMainBuildingLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> _003COutbuildingLoots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationBuildingLootDescription _003CCompoundWallLoot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<Vector3> _003CMainBuildingLootTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> _003COutbuildingLootTeleportOutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ArchitectTableDescription _003CArchitectTableDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CMainBuildingEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<int, OutbuildingSlotDescription> _003COutbuildingsEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HashSet<int> _003CCompoundWallEntities_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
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

		public AABB Aabb
		{
			[CompilerGenerated]
			get
			{
				return _003CAabb_003Ek__BackingField;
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

		public IReadOnlyList<Vector3> LootPlotTeleportOutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CLootPlotTeleportOutPoints_003Ek__BackingField;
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

		public Vector3 BuilderConstructionSlotsPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CBuilderConstructionSlotsPosition_003Ek__BackingField;
			}
		}

		public LocationPlotConstructionSlotDescription MainBuildingSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingSlot_003Ek__BackingField;
			}
		}

		public MainBuildingEntityIds MainBuildingEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingEntityIds_003Ek__BackingField;
			}
		}

		public LocationPlotConstructionSlotDescription CompoundWallSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallSlot_003Ek__BackingField;
			}
		}

		public CompoundWallEntityIds CompoundWallEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallEntityIds_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> OutbuildingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingEntityIds> OutbuildingEntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingEntityIds_003Ek__BackingField;
			}
		}

		public LocationBuildingLootDescription MainBuildingLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingLoot_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> OutbuildingLoots
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingLoots_003Ek__BackingField;
			}
		}

		public LocationBuildingLootDescription CompoundWallLoot
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallLoot_003Ek__BackingField;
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

		public ArchitectTableDescription ArchitectTableDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CArchitectTableDescription_003Ek__BackingField;
			}
		}

		public HashSet<int> MainBuildingEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CMainBuildingEntities_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<int, OutbuildingSlotDescription> OutbuildingsEntities
		{
			[CompilerGenerated]
			get
			{
				return _003COutbuildingsEntities_003Ek__BackingField;
			}
		}

		public HashSet<int> CompoundWallEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CCompoundWallEntities_003Ek__BackingField;
			}
		}

		public PlotDescription(Vector3 position, Quaternion orientation, IReadOnlyList<OBB> obbs, AABB aabb, OrientedPoint enter, IReadOnlyList<OrientedPoint> characterPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> vehiclePlotTeleportOutPoints, IReadOnlyList<Vector3> lootPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> characterBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleSlotsVehicleTeleportOutPoints, Vector3 rentSignPosition, Vector3 builderConstructionSlotsPosition, LocationPlotConstructionSlotDescription mainBuildingSlot, LocationPlotConstructionSlotDescription compoundWallSlot, IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> outbuildingSlots, MainBuildingEntityIds mainBuildingEntityIds, Dictionary<OutbuildingSlotDescription, OutbuildingEntityIds> outbuildingEntityIds, CompoundWallEntityIds compoundWallEntityIds, LocationBuildingLootDescription mainBuildingLoot, Dictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> outbuildingLoots, LocationBuildingLootDescription compoundWallLoot, IReadOnlyList<Vector3> mainBuildingLootTeleportOutPoints, IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> outbuildingLootTeleportOutPoints, ArchitectTableDescription architectTableDescription, HashSet<int> mainBuildingEntities, IReadOnlyDictionary<int, OutbuildingSlotDescription> outbuildingsEntities, HashSet<int> compoundWallEntities)
		{
		}
	}
}
