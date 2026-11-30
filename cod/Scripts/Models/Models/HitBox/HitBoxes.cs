using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.Physics.PhysicsBodies;
using Models.References.Character;

namespace Models.HitBox
{
	public static class HitBoxes
	{
		private const int _vectorDataSize = 3;

		private static readonly float[] _unitYData;

		private static readonly float[] _vectorResult;

		private const int _shapesStartCapacity = 8;

		private static int[] _sphereShapeIds;

		private static int[] _capsuleShapeIds;

		private static int[] _boxShapeIds;

		private static int[] _hullShapeIds;

		public static int AddSkeletonHitBox(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, int skeletonIndex, SkeletonHitBoxConfig hitBoxDescription, Span<float> hitBoxesBonesData, int boneHitBoxesBonesDataSize, int skeletonHitBoxesBonesDataSize)
		{
			return 0;
		}

		public static int AddTransformHitBox(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, TransformHitBoxDescription hitBoxDescription, [In][IsReadOnly] ref Vector3 worldPosition, [In][IsReadOnly] ref Quaternion worldOrientation)
		{
			return 0;
		}

		public static void AddHitBoxPart(HitBoxesData data, int hitType, byte surfaceType, HitBoxShapeType shapeType, int shapeId)
		{
		}

		private static int AddHitBoxData(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, int hitBoxesPartsStartPointer, int spheresCount, int capsulesCount, int boxesCount, int hullsCount)
		{
			return 0;
		}

		public static int AddHitBox(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, int partsStartPointer, int partsCount, float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
		{
			return 0;
		}

		private static void UpdateShapeIdsCapacity(int spheresCount, int capsulesCount, int boxesCount, int hullsCount)
		{
		}

		public static void Clear(HitBoxesData data)
		{
		}
	}
}
