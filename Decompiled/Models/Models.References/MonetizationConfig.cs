using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class MonetizationConfig
{
	public bool IsCryptoCoinsPackEnabled { get; }

	public bool IsShopPackEnabled { get; }

	public MonetizationConfig(bool isCryptoCoinsPackEnabled, bool isShopPackEnabled)
	{
	}
}
