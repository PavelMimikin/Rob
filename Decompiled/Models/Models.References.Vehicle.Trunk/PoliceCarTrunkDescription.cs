using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Trunk;

[BinarySerializable]
public class PoliceCarTrunkDescription : MyEnumItem
{
	public Func<CarTrunkDescription> CarTrunkFunc { get; }

	public CarTrunkDescription CarTrunk => null;

	public PoliceCarTrunkDescription(string id, int index, Func<CarTrunkDescription> carTrunkFunc)
		: base(null, 0)
	{
	}
}
