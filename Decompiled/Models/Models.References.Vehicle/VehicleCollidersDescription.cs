using System.Numerics;
using Models.Physics.Shapes.Compound;
using Models.References.Character;
using Models.References.Colliders;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle;

[BinarySerializable]
public class VehicleCollidersDescription : MyEnumItem
{
	private CollidersDescription _garageSlotColliders;

	public TransformHitBoxDescription TransformHitBoxDescription { get; }

	public CompoundShape CollidersShapeRelativeToPivot { get; }

	public Vector3 BoundingBoxLocalPositionRelativeToPivot { get; }

	public Vector3 BoundingBoxSize { get; }

	public CollidersDescription GarageSlotColliders => null;

	public VehicleCollidersDescription(string id, int index, TransformHitBoxDescription transformHitBoxDescription, CompoundShape collidersShapeRelativeToPivot, in Vector3 boundingBoxLocalPositionRelativeToPivot, in Vector3 boundingBoxSize)
		: base(null, 0)
	{
	}

	private CollidersDescription CalculateGarageSlotColliders()
	{
		return null;
	}
}
