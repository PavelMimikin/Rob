using System;
using Framework.Replication.Enum;
using Models.References.Cop;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.Cop;

public static class PoliceBadgeDescriptions
{
	private static readonly Enum<PoliceBadgeDescription> _enum;

	public static ReadOnlyEnum<PoliceBadgeDescription> Enum => null;

	public static PoliceBadgeDescription Tier1 { get; }

	public static PoliceBadgeDescription Tier2 { get; }

	public static PoliceBadgeDescription Tier3 { get; }

	private static PoliceBadgeDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc)
	{
		return null;
	}
}
