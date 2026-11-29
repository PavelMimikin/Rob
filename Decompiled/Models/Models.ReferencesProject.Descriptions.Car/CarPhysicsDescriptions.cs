using System.Numerics;
using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarPhysicsDescriptions
{
	private static readonly Enum<CarPhysicsDescription> _enum;

	public static ReadOnlyEnum<CarPhysicsDescription> Enum => null;

	public static CarPhysicsDescription PoliceCar_1 { get; }

	public static CarPhysicsDescription PoliceLonghornOutrider_1 { get; }

	public static CarPhysicsDescription FukurouSpark_1 { get; }

	public static CarPhysicsDescription FukurouTensa_1 { get; }

	public static CarPhysicsDescription LonghornTitan_1 { get; }

	public static CarPhysicsDescription LonghornWild_1 { get; }

	public static CarPhysicsDescription LonghornVan_1 { get; }

	public static CarPhysicsDescription RoyalE_1 { get; }

	public static CarPhysicsDescription RoyalJ_1 { get; }

	public static CarPhysicsDescription RoyalJ_2 { get; }

	public static CarPhysicsDescription BulettiSoltempra_1 { get; }

	private static CarPhysicsDescription New(string id, Vector3 inertiaBoxShapeSize, float mass, float gravity, float centerOfMassBiasAlongZ, float centerOfMassHeightOffset, float downForceCoefficient)
	{
		return null;
	}
}
