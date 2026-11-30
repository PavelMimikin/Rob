using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.Shapes.Compound;
using Models.References.Character;
using Models.References.Colliders;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle
{
	[BinarySerializable]
	public class VehicleCollidersDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly TransformHitBoxDescription _003CTransformHitBoxDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CompoundShape _003CCollidersShapeRelativeToPivot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxLocalPositionRelativeToPivot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CBoundingBoxSize_003Ek__BackingField;

		private CollidersDescription _garageSlotColliders;

		public TransformHitBoxDescription TransformHitBoxDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CTransformHitBoxDescription_003Ek__BackingField;
			}
		}

		public CompoundShape CollidersShapeRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CCollidersShapeRelativeToPivot_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxLocalPositionRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxLocalPositionRelativeToPivot_003Ek__BackingField;
			}
		}

		public Vector3 BoundingBoxSize
		{
			[CompilerGenerated]
			get
			{
				return _003CBoundingBoxSize_003Ek__BackingField;
			}
		}

		public CollidersDescription GarageSlotColliders
		{
			get
			{
				return null;
			}
		}

		public VehicleCollidersDescription(string id, int index, TransformHitBoxDescription transformHitBoxDescription, CompoundShape collidersShapeRelativeToPivot, [In][IsReadOnly] ref Vector3 boundingBoxLocalPositionRelativeToPivot, [In][IsReadOnly] ref Vector3 boundingBoxSize)
			: base(null, 0)
		{
		}

		private CollidersDescription CalculateGarageSlotColliders()
		{
			return null;
		}
	}
}
