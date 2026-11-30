using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.MathUtils
{
	[IsReadOnly]
	[BinarySerializable]
	public struct AABB
	{
		[CompilerGenerated]
		private readonly Vector3 _003CMin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CMax_003Ek__BackingField;

		public Vector3 Min
		{
			[CompilerGenerated]
			get
			{
				return _003CMin_003Ek__BackingField;
			}
		}

		public Vector3 Max
		{
			[CompilerGenerated]
			get
			{
				return _003CMax_003Ek__BackingField;
			}
		}

		public Vector3 Center
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		public AABB(Vector3 min, Vector3 max)
		{
			_003CMin_003Ek__BackingField = default(Vector3);
			_003CMax_003Ek__BackingField = default(Vector3);
		}

		public float GetPerimeter()
		{
			return 0f;
		}

		public AABB GetUnion(AABB other)
		{
			return default(AABB);
		}

		public bool Contains(AABB other)
		{
			return false;
		}

		public bool Overlaps(AABB other)
		{
			return false;
		}

		public bool Overlaps(float otherMinX, float otherMinY, float otherMinZ, float otherMaxX, float otherMaxY, float otherMaxZ)
		{
			return false;
		}

		public AABB Extend(float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
		{
			return default(AABB);
		}

		public bool Contains(Vector3 point)
		{
			return false;
		}
	}
}
