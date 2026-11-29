using System;
using Framework.Replication.Enum;
using Models.References.Cargo;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Inventory;

public static class CumulativeCargoDescriptions
{
	private static readonly Enum<CumulativeCargoDescription> _enum;

	public static ReadOnlyEnum<CumulativeCargoDescription> Enum => null;

	public static CumulativeCargoDescription BushGrowing1 { get; }

	public static CumulativeCargoDescription BushGrowing2 { get; }

	public static CumulativeCargoDescription BushGrowing3 { get; }

	public static CumulativeCargoDescription SoftCrystal1 { get; }

	public static CumulativeCargoDescription SoftCrystal2 { get; }

	public static CumulativeCargoDescription SoftCrystal3 { get; }

	private static CumulativeCargoDescription New(string id, int maxPointsAmount, Func<CargoDescription> cargoForConversion)
	{
		return null;
	}
}
