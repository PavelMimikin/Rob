using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public enum BillOfSaleType : byte
{
	Plot,
	Settlement
}
