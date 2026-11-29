using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo;

[BinarySerializable]
public class CargoExchangerDescription : MyEnumItem
{
	public bool IsSettlementLocked { get; }

	public CargoExchangerDescription(string id, int index, bool isSettlementLocked)
		: base(null, 0)
	{
	}
}
