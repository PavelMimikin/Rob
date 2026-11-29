using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.ShopPack;

namespace Models.ReferencesProject.Descriptions.ShopPack;

public static class ShopPackDescriptions
{
	private static readonly Enum<ShopPackDescription> _enum;

	public static ReadOnlyEnum<ShopPackDescription> Enum => null;

	public static ShopPackDescription DriftPack { get; }

	public static ShopPackDescription StreetkidPack { get; }

	public static ShopPackDescription VengeancePack { get; }

	public static ShopPackDescription KingpinPack { get; }

	public static ShopPackDescription DesertPack { get; }

	public static ShopPackDescription ApexPack { get; }

	public static ShopPackDescription HooliganPack { get; }

	public static ShopPackDescription AgentPack { get; }

	public static ShopPackDescription RedHillPack { get; }

	public static ShopPackDescription HustlePack { get; }

	public static ShopPackDescription CozyPinkPack { get; }

	public static ShopPackDescription LinePack { get; }

	public static ShopPackDescription GasolinePack { get; }

	public static ShopPackDescription WoodenPack { get; }

	public static ShopPackDescription Mask16Type1Paint2Pack { get; }

	public static ShopPackDescription Mask17Type1Paint1Pack { get; }

	public static ShopPackDescription Mask18Type1Paint1Pack { get; }

	public static ShopPackDescription Mask21Type1Paint1Pack { get; }

	public static ShopPackDescription Mask13Type1Paint1Pack { get; }

	public static ShopPackDescription Mask9Type1Paint3Pack { get; }

	public static ShopPackDescription Mask6Type1Paint2Pack { get; }

	public static ShopPackDescription Mask12Type1Paint1Pack { get; }

	public static ShopPackDescription Mask15Type1Paint1Pack { get; }

	public static ShopPackDescription Mask36Type1Paint1Pack { get; }

	public static ShopPackDescription Mask33Type1Paint1Pack { get; }

	public static ShopPackDescription Bag26Type1Paint1Pack { get; }

	public static ShopPackDescription Cb45S1Pack { get; }

	public static ShopPackDescription Dp9S2Pack { get; }

	public static ShopPackDescription ApScalarS1Pack { get; }

	public static ShopPackDescription Pdw90S5Pack { get; }

	public static ShopPackDescription Pdw90S7Pack { get; }

	public static ShopPackDescription Drm14S4Pack { get; }

	public static ShopPackDescription Rc556S2Pack { get; }

	public static ShopPackDescription Rc556S1Pack { get; }

	private static ShopPackDescription New(string id, IReadOnlyList<ShopPackItemDescription> contents, int cryptoCoinsPrice, long availabilityStartTs = 0L, long availabilityEndTs = 0L, bool isPermanent = false, bool isHidden = false)
	{
		return null;
	}

	private static ShopPackItemDescription Item<TItem>(TItem item)
	{
		return null;
	}
}
