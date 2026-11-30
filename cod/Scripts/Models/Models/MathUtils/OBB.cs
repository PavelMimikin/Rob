using System.Numerics;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.MathUtils
{
	[IsReadOnly]
	[BinarySerializable]
	public struct OBB
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CHalfSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CRotation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CAxisX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CAxisY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CAxisZ_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Vector3 HalfSize
		{
			[CompilerGenerated]
			get
			{
				return _003CHalfSize_003Ek__BackingField;
			}
		}

		public Quaternion Rotation
		{
			[CompilerGenerated]
			get
			{
				return _003CRotation_003Ek__BackingField;
			}
		}

		public Vector3 AxisX
		{
			[CompilerGenerated]
			get
			{
				return _003CAxisX_003Ek__BackingField;
			}
		}

		public Vector3 AxisY
		{
			[CompilerGenerated]
			get
			{
				return _003CAxisY_003Ek__BackingField;
			}
		}

		public Vector3 AxisZ
		{
			[CompilerGenerated]
			get
			{
				return _003CAxisZ_003Ek__BackingField;
			}
		}

		public OBB(Vector3 position, Vector3 halfSize, Quaternion rotation)
		{
			_003CPosition_003Ek__BackingField = default(Vector3);
			_003CHalfSize_003Ek__BackingField = default(Vector3);
			_003CRotation_003Ek__BackingField = default(Quaternion);
			_003CAxisX_003Ek__BackingField = default(Vector3);
			_003CAxisY_003Ek__BackingField = default(Vector3);
			_003CAxisZ_003Ek__BackingField = default(Vector3);
		}

		public bool Contains(Vector3 point)
		{
			return false;
		}
	}
}
