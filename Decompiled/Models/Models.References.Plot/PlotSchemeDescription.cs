using System.Collections.Generic;
using System.Numerics;
using Framework.Core.Identified;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Colliders;
using Models.References.Interact;
using Models.References.Location;

namespace Models.References.Plot;

public class PlotSchemeDescription : Identified
{
	public CollidersDescription Colliders { get; }

	public IReadOnlyList<OBB> Obbs { get; }

	public IReadOnlyList<OBB> WallObbs { get; }

	public BoxColliderDescription BlockingCollider { get; }

	public OrientedPoint Enter { get; }

	public IReadOnlyList<OrientedPoint> CharacterPlotTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> VehiclePlotTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> CharacterBuilderTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> VehicleBuilderTeleportOutPoints { get; }

	public IReadOnlyList<OrientedPoint> VehicleSlotsVehicleTeleportOutPoints { get; }

	public Vector3 RentSignPosition { get; }

	public Vector3 RentMarkerPosition { get; }

	public Vector3 BuilderConstructionSlotsPosition { get; }

	public PlotConstructionSlotDescription MainBuildingSlot { get; }

	public PlotConstructionSlotDescription CompoundWallSlot { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> OutbuildingSlots { get; }

	public Vector3 MainBuildingLootPosition { get; }

	public Vector3 CompoundWallLootPosition { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> OutbuildingLootPositions { get; }

	public IReadOnlyList<Vector3> MainBuildingLootTeleportOutPoints { get; }

	public IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> OutbuildingLootTeleportOutPoints { get; }

	public CollidersDescription ArchitectTableColliders { get; }

	public IReadOnlyList<OBB> ArchitectTableObbs { get; }

	public InteractDescription ArchitectTableInteractDescription { get; }

	public Vector3 EmptySpotPlotLootPosition { get; }

	public Vector3 OccupiedSpotPlotLootPosition { get; }

	public float DiagonalSizeXZ { get; }

	public static PlotSchemeDescription SettlementPlotScheme3 { get; }

	private PlotSchemeDescription(string id, IReadOnlyList<OBB> obbs, IReadOnlyList<OBB> wallObbs, OrientedPoint enter, IReadOnlyList<OrientedPoint> characterPlotTeleportOutPoints, IReadOnlyList<OrientedPoint> vehiclePlotTeleportOutPoints, IReadOnlyList<OrientedPoint> characterBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleBuilderTeleportOutPoints, IReadOnlyList<OrientedPoint> vehicleSlotsVehicleTeleportOutPoints, PlotConstructionSlotDescription mainBuildingSlot, PlotConstructionSlotDescription compoundWallSlot, IReadOnlyDictionary<OutbuildingSlotDescription, PlotConstructionSlotDescription> outbuildingSlots, Vector3 rentSignPosition, Vector3 rentMarkerPosition, Vector3 builderConstructionSlotsPosition, Vector3 mainBuildingLootPosition, Vector3 compoundWallLootPosition, IReadOnlyDictionary<OutbuildingSlotDescription, Vector3> outbuildingLootPositions, IReadOnlyList<Vector3> mainBuildingLootTeleportOutPoints, IReadOnlyDictionary<OutbuildingSlotDescription, IReadOnlyList<Vector3>> outbuildingLootTeleportOutPoints, CollidersDescription architectTableColliders, IReadOnlyList<OBB> architectTableObbs, InteractDescription architectTableInteractDescription, CollidersDescription colliders, Vector3 emptySpotPlotLootPosition, Vector3 occupiedSpotPlotLootPosition)
		: base(null)
	{
	}
}
