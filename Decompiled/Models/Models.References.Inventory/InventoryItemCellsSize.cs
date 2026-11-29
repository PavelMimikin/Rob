using System;
using References.Attributes;

namespace Models.References.Inventory;

[BinarySerializable]
public readonly struct InventoryItemCellsSize(int countX, int countY) : IEquatable<InventoryItemCellsSize>
{
	public int CountX { get; } = 0;

	public int CountY { get; } = 0;

	public bool Equals(int countX, int countY)
	{
		return false;
	}

	public bool Equals(InventoryItemCellsSize other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
