using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.BuildingLoot;
using Models.References.Location;

namespace Models.References.Plot;

public class PlotDescription
{
	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public AABB Aabb { get; }

	public OrientedPoint Enter { get; }

	public IReadOnlyList<OrientedPoint> CharacterPlotTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> VehiclePlotTeleportOutPoints { get; }

	public IReadOnlyList<Vector3> LootPlotTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> CharacterBuilderTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> VehicleBuilderTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> VehicleSlotsVehicleTeleportOutPoints { get; }

	public Vector3 RentSignPosition { get; }

	public Vector3 BuilderConstructionSlotsPosition { get; }

	public LocationPlotConstructionSlotDescription MainBuildingSlot { get; }

	public MainBuildingEntityIds MainBuildingEntityIds { get; }

	public LocationPlotConstructionSlotDescription CompoundWallSlot { get; }

	public CompoundWallEntityIds CompoundWallEntityIds { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> OutbuildingSlots { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, OutbuildingEntityIds> OutbuildingEntityIds { get; }

	public LocationBuildingLootDescription MainBuildingLoot { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> OutbuildingLoots { get; }

	public LocationBuildingLootDescription CompoundWallLoot { get; }

	public IReadOnlyList<Vector3> MainBuildingLootTeleportOutPoints { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> OutbuildingLootTeleportOutPoints { get; }

	public ArchitectTableDescription ArchitectTableDescription { get; }

	public HashSet<int> MainBuildingEntities { get; }

	public IReadOnlyDictionary<int, OutbuildingSlotDescription> OutbuildingsEntities { get; }

	public HashSet<int> CompoundWallEntities { get; }

	public PlotDescription(Vector3 position, Quaternion orientation, IReadOnlyList<OBB> obbs, AABB aabb, OrientedPoint enter, IReadOnlyList<OrientedPoint> characterPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> vehiclePlotTeleportOutPoints, IReadOnlyList<Vector3> lootPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> characterBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleSlotsVehicleTeleportOutPoints, Vector3 rentSignPosition, Vector3 builderConstructionSlotsPosition, LocationPlotConstructionSlotDescription mainBuildingSlot, LocationPlotConstructionSlotDescription compoundWallSlot, IReadOnlyDictionary<OutbuildingSlotDescription, LocationPlotConstructionSlotDescription> outbuildingSlots, MainBuildingEntityIds mainBuildingEntityIds, Dictionary<OutbuildingSlotDescription, OutbuildingEntityIds> outbuildingEntityIds, CompoundWallEntityIds compoundWallEntityIds, LocationBuildingLootDescription mainBuildingLoot, Dictionary<OutbuildingSlotDescription, LocationBuildingLootDescription> outbuildingLoots, LocationBuildingLootDescription compoundWallLoot, IReadOnlyList<Vector3> mainBuildingLootTeleportOutPoints, IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> outbuildingLootTeleportOutPoints, ArchitectTableDescription architectTableDescription, HashSet<int> mainBuildingEntities, IReadOnlyDictionary<int, OutbuildingSlotDescription> outbuildingsEntities, HashSet<int> compoundWallEntities)
	{
	}
}
