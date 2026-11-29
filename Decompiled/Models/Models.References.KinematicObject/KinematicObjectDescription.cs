using Models.References.Colliders;
using References.Attributes;

namespace Models.References.KinematicObject;

[BinarySerializable]
public class KinematicObjectDescription
{
	public CollidersDescription Colliders { get; }

	public KinematicObjectDescription(CollidersDescription colliders)
	{
	}
}
