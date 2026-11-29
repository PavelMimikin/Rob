using Framework.Replication.EnumItem;
using References.Attributes;

namespace Models.References.Vip;

[BinarySerializable]
public class VipTariffDescription : EnumItem
{
	public long DurationMs { get; }

	public int CryptoCoinsPrice { get; }

	public VipTariffDescription(string id, int index, long durationMs, int cryptoCoinsPrice)
		: base(null, 0)
	{
	}
}
