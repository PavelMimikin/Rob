using Framework.Replication.Enum;
using Models.References.Location.LocationTraders;

namespace Models.ReferencesProject.Descriptions.Location.LocationTraders;

public static class NPCDescriptions
{
	private static readonly Enum<NPCDescription> _enum;

	public static ReadOnlyEnum<NPCDescription> Enum => null;

	public static NPCDescription MAsianWhite { get; }

	public static NPCDescription MEuWhite { get; }

	public static NPCDescription FEuWhite { get; }

	public static NPCDescription Laptop { get; }

	public static NPCDescription TraderTruck { get; }

	public static NPCDescription Huckster { get; }

	public static NPCDescription MCivilian01 { get; }

	public static NPCDescription MCivilian02 { get; }

	public static NPCDescription MCivilian03 { get; }

	public static NPCDescription MCivilian04 { get; }

	public static NPCDescription MCivilian05 { get; }

	public static NPCDescription MCivilian06 { get; }

	public static NPCDescription FCivilian01 { get; }

	public static NPCDescription FCivilian02 { get; }

	public static NPCDescription FWaitress01 { get; }

	public static NPCDescription MRefueller01 { get; }

	public static NPCDescription FRefueller01 { get; }

	public static NPCDescription MGunsmith01 { get; }

	public static NPCDescription FPharmacist01 { get; }

	private static NPCDescription New(string id)
	{
		return null;
	}
}
