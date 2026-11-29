using Framework.Replication.Enum;
using Models.References.BreakableCollider;

namespace Models.ReferencesProject.Descriptions.Collider;

public static class BreakableColliderDescriptions
{
	private static readonly Enum<BreakableColliderDescription> _enum;

	public static ReadOnlyEnum<BreakableColliderDescription> Enum => null;

	public static BreakableColliderDescription DefaultGlass { get; }

	public static BreakableColliderDescription DefaultGlassSmall { get; }

	public static BreakableColliderDescription DefaultGlassMedium { get; }

	public static BreakableColliderDescription GlassWindowThreeParts { get; }

	public static BreakableColliderDescription CubeGlass { get; }

	public static BreakableColliderDescription CubeGlassSmall { get; }

	public static BreakableColliderDescription CubeGlassMedium { get; }

	public static BreakableColliderDescription Vase { get; }

	public static BreakableColliderDescription ShippingBox { get; }

	public static BreakableColliderDescription CubeBreakableWall { get; }

	public static BreakableColliderDescription Roadsign01 { get; }

	public static BreakableColliderDescription Roadsign02 { get; }

	public static BreakableColliderDescription Roadsign03 { get; }

	public static BreakableColliderDescription Roadsign04 { get; }

	public static BreakableColliderDescription Roadsign05 { get; }

	public static BreakableColliderDescription CactusBreakable { get; }

	public static BreakableColliderDescription CactusBig05Breakable { get; }

	public static BreakableColliderDescription CactusBig06Breakable { get; }

	public static BreakableColliderDescription CactusBig07Breakable { get; }

	public static BreakableColliderDescription Roadpole01 { get; }

	public static BreakableColliderDescription DesertRoadsign01 { get; }

	public static BreakableColliderDescription DesertRoadsign02 { get; }

	public static BreakableColliderDescription DesertRoadsign03 { get; }

	public static BreakableColliderDescription DesertRoadsign04 { get; }

	public static BreakableColliderDescription DesertRoadsign05 { get; }

	public static BreakableColliderDescription DesertRoadsign06 { get; }

	public static BreakableColliderDescription DesertRoadsign07 { get; }

	public static BreakableColliderDescription DesertRoadsign08 { get; }

	public static BreakableColliderDescription DesertRoadsign09 { get; }

	public static BreakableColliderDescription DesertRoadsign10 { get; }

	public static BreakableColliderDescription DesertRoadsign11 { get; }

	public static BreakableColliderDescription DesertRoadsign12 { get; }

	public static BreakableColliderDescription DesertRoadsign13 { get; }

	public static BreakableColliderDescription DesertRoadsign14 { get; }

	public static BreakableColliderDescription LadderGlass01 { get; }

	public static BreakableColliderDescription LadderGlass02 { get; }

	public static BreakableColliderDescription LadderGlass03 { get; }

	public static BreakableColliderDescription LadderGlass04 { get; }

	public static BreakableColliderDescription RoadCone01 { get; }

	public static BreakableColliderDescription DefaultGlassSmallInside { get; }

	public static BreakableColliderDescription DefaultGlassSmallInsideAndInteractThrough { get; }

	private static BreakableColliderDescription New(string id, byte surfaceType, int hitType, bool isBreakableByVehicleCollision, bool isBreakableByShot, bool isBreakableByMelee, bool isBreakableByGrenadeDamage, bool isBreakableBySimpleDotPhysicsFlyThrough, bool increaseDetentionPointsForBreak)
	{
		return null;
	}
}
