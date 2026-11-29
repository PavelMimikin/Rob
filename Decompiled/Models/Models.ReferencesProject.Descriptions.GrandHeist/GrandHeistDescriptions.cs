using Framework.Replication.Enum;
using Models.References.GrandHeist;

namespace Models.ReferencesProject.Descriptions.GrandHeist;

public static class GrandHeistDescriptions
{
	private static readonly Enum<GrandHeistDescription> _enum;

	public static ReadOnlyEnum<GrandHeistDescription> Enum => null;

	public static GrandHeistDescription PoliceArsenal { get; }

	public static GrandHeistDescription Bank { get; }

	public static GrandHeistDescription BulettiSoltempra { get; }

	public static GrandHeistDescription BulettiSoltempraAttempt { get; }

	public static GrandHeistDescription MuseumSpecialShowcaseExhibit { get; }

	public static GrandHeistDescription MuseumSpecialShowcaseExhibitAttempt { get; }

	private static GrandHeistDescription New(string id)
	{
		return null;
	}
}
