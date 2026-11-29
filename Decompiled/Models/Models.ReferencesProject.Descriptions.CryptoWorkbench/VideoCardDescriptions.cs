using System;
using Framework.Replication.Enum;
using Models.References.CryptoFarm;
using Models.References.Inventory;

namespace Models.ReferencesProject.Descriptions.CryptoWorkbench;

public static class VideoCardDescriptions
{
	private static readonly Enum<VideoCardDescription> _enum;

	public static ReadOnlyEnum<VideoCardDescription> Enum => null;

	public static VideoCardDescription Card1 { get; }

	public static VideoCardDescription BrokenCard { get; }

	private static VideoCardDescription New(string id, int resource, int power, Func<InventoryItemDescription> itemFunc)
	{
		return null;
	}
}
