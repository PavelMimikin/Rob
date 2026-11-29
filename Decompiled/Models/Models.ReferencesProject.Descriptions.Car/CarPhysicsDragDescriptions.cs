using Framework.Replication.Enum;
using Models.References.Car;

namespace Models.ReferencesProject.Descriptions.Car;

public static class CarPhysicsDragDescriptions
{
	private static readonly Enum<CarPhysicsDragDescription> _enum;

	public static ReadOnlyEnum<CarPhysicsDragDescription> Enum => null;

	public static CarPhysicsDragDescription PoliceCar_1 { get; }

	public static CarPhysicsDragDescription FukurouSpark_1 { get; }

	public static CarPhysicsDragDescription FukurouTensa_1 { get; }

	public static CarPhysicsDragDescription LonghornTitan_1 { get; }

	public static CarPhysicsDragDescription LonghornTitan_2 { get; }

	public static CarPhysicsDragDescription PoliceLonghornOutrider_1 { get; }

	public static CarPhysicsDragDescription LonghornWild_1 { get; }

	public static CarPhysicsDragDescription LonghornWild_3 { get; }

	public static CarPhysicsDragDescription LonghornVan_1 { get; }

	public static CarPhysicsDragDescription RoyalE_1 { get; }

	public static CarPhysicsDragDescription RoyalJ_1 { get; }

	public static CarPhysicsDragDescription BulettiSoltempra_1 { get; }

	private static CarPhysicsDragDescription New(string id, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
	{
		return null;
	}
}
