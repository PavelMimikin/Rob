using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.VigilantNpc;

[BinarySerializable]
public class VigilantNpcDescription : MyEnumItem
{
	public Func<PhysicsCapsuleDescription> PhysicsCapsuleFunc { get; }

	public PhysicsCapsuleDescription PhysicsCapsule => null;

	public VigilantNpcDescription(string id, int index, Func<PhysicsCapsuleDescription> physicsCapsuleFunc)
		: base(null, 0)
	{
	}
}
