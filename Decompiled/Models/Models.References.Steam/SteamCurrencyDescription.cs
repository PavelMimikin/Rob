using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Steam;

[BinarySerializable]
public class SteamCurrencyDescription : MyEnumItem
{
	public int AmountStep { get; }

	public SteamCurrencyDescription(string id, int index, int amountStep)
		: base(null, 0)
	{
	}
}
