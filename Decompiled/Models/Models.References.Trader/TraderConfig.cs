using References.Attributes;

namespace Models.References.Trader;

[BinarySerializable]
public class TraderConfig
{
	public ExpiringResourceDescription GetCashItemCountExpiringResource { get; }

	public bool IsBlockedUnderRaid { get; }

	public TraderConfig(ExpiringResourceDescription getCashItemCountExpiringResource, bool isBlockedUnderRaid)
	{
	}
}
