using System;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MetalDetector;

[BinarySerializable]
public class MetalDetectorDescription : MyEnumItem
{
	public Func<PhysicsMetalDetectorDescription> PhysicsDescriptionFunc { get; }

	public PhysicsMetalDetectorDescription PhysicsDescription => null;

	public MetalDetectorDescription(string id, int index, Func<PhysicsMetalDetectorDescription> physicsDescriptionFunc)
		: base(null, 0)
	{
	}
}
