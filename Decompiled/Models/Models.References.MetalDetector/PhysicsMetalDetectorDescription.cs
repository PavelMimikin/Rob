using System.Collections.Generic;
using System.Numerics;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MetalDetector;

[BinarySerializable]
public class PhysicsMetalDetectorDescription : MyEnumItem
{
	public Vector3 DetectAreaSize { get; }

	public IReadOnlyList<PhysicBoxDescription> Colliders { get; }

	public PhysicsMetalDetectorDescription(string id, int index, Vector3 detectAreaSize, IReadOnlyList<PhysicBoxDescription> colliders)
		: base(null, 0)
	{
	}
}
