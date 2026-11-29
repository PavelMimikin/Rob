using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References;

[BinarySerializable]
public class CryptoCoinsPackDescription : MyEnumItem
{
	public int CryptoCoinsCount { get; }

	public int BaseCryptoCoinsCount { get; }

	public int BonusCryptoCoinsCount { get; }

	public float Discount { get; }

	public CryptoCoinsPackDescription(string id, int index, int baseCryptoCoinsCount, int bonusCryptoCoinsCount, float discount)
		: base(null, 0)
	{
	}
}
