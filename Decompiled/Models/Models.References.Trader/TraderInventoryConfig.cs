using System;
using References.Attributes;

namespace Models.References.Trader;

[BinarySerializable]
public class TraderInventoryConfig
{
	public Func<TraderInventoryDescription> LaptopFunc { get; }

	public TraderInventoryDescription Laptop => null;

	public TraderInventoryConfig(Func<TraderInventoryDescription> laptopFunc)
	{
	}
}
