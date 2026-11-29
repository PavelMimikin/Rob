using System.Numerics;
using References.Attributes;

namespace Models.References.MetalDetector;

[BinarySerializable]
public class PhysicBoxDescription
{
	public Vector3 Position { get; }

	public Quaternion Orientation { get; }

	public Vector3 Size { get; }

	public PhysicBoxDescription(Vector3 position, Quaternion orientation, Vector3 size)
	{
	}
}
