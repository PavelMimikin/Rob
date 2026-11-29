using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFBodyDescription : MyEnumItem
{
	public bool IsAvailable { get; }

	public int CryptoCoinsPrice { get; }

	public int CompensationCryptoCoins { get; }

	public int ImprisonmentYearsRequired { get; }

	public bool IsHidden { get; }

	public bool HasPrice => false;

	public (int cryptoCoinsPrice, int imprisonmentYearsRequired) BuyParams => default;

	public CharacterFBodyDescription(string id, int index, bool isAvailable, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, int compensationCryptoCoins = 0)
		: base(null, 0)
	{
	}
}
