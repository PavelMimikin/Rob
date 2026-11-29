using References.Attributes;

namespace Models.References.VendorTree;

[BinarySerializable]
public class VendorTreeConfig
{
	public ExpiringResourceDescription GetLockedNodesPriceItemsCountExpiringResource { get; }

	public float AlwaysCountedPriceItemThreshold { get; }

	public bool IsBlockedUnderRaid { get; }

	public VendorTreeConfig(ExpiringResourceDescription getLockedNodesPriceItemsCountExpiringResource, float alwaysCountedPriceItemThreshold, bool isBlockedUnderRaid)
	{
	}
}
