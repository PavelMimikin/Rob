using System.Numerics;
using References.Attributes;

namespace Models.References.KinematicObject;

[BinarySerializable]
public class KinematicObjectMovementDescription
{
	public Vector3 Position1 { get; }

	public Quaternion Orientation1 { get; }

	public Vector3 Position2 { get; }

	public Quaternion Orientation2 { get; }

	public KinematicObjectMovementDescription(in Vector3 position1, in Quaternion orientation1, in Vector3 position2, in Quaternion orientation2)
	{
	}
}
