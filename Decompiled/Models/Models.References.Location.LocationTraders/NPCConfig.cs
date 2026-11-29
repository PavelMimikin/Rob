using System;
using References.Attributes;

namespace Models.References.Location.LocationTraders;

[BinarySerializable]
public class NPCConfig
{
	public Func<NPCDescription> LaptopFunc { get; }

	public NPCDescription Laptop => null;

	public NPCConfig(Func<NPCDescription> laptopFunc)
	{
	}
}
