using Framework.Replication.Enum;
using Models.References.PointOfInterest;

namespace Models.ReferencesProject.Descriptions.PointOfInterest;

public static class PointOfInterestDescriptions
{
	private static readonly Enum<PointOfInterestDescription> _enum;

	public static ReadOnlyEnum<PointOfInterestDescription> Enum => null;

	public static PointOfInterestDescription Fountain { get; }

	public static PointOfInterestDescription Carpet { get; }

	public static PointOfInterestDescription Trashbin { get; }

	public static PointOfInterestDescription ElectroBox { get; }

	public static PointOfInterestDescription Jacket { get; }

	private static PointOfInterestDescription New(string id, long useTime)
	{
		return null;
	}
}
