using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using References.Attributes;

namespace Models.References
{
	[IsReadOnly]
	[BinarySerializable]
	public struct TripodDescription
	{
		[CompilerGenerated]
		private readonly float _003CHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CShoulderOffset_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHand_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CDistance_003Ek__BackingField;

		public float Height
		{
			[CompilerGenerated]
			get
			{
				return _003CHeight_003Ek__BackingField;
			}
		}

		public Vector3 ShoulderOffset
		{
			[CompilerGenerated]
			get
			{
				return _003CShoulderOffset_003Ek__BackingField;
			}
		}

		public float Hand
		{
			[CompilerGenerated]
			get
			{
				return _003CHand_003Ek__BackingField;
			}
		}

		public float Distance
		{
			[CompilerGenerated]
			get
			{
				return _003CDistance_003Ek__BackingField;
			}
		}

		public TripodDescription(float height, Vector3 shoulderOffset, float hand, float distance = 0f)
		{
			_003CHeight_003Ek__BackingField = 0f;
			_003CShoulderOffset_003Ek__BackingField = default(Vector3);
			_003CHand_003Ek__BackingField = 0f;
			_003CDistance_003Ek__BackingField = 0f;
		}

		public static TripodDescription Lerp([In][IsReadOnly] ref TripodDescription from, [In][IsReadOnly] ref TripodDescription to, float t)
		{
			return default(TripodDescription);
		}

		public Vector3 GetOffset([In][IsReadOnly] ref Vector3 direction, bool isLeftShoulderView, out Vector3 handPosition)
		{
			handPosition = default(Vector3);
			return default(Vector3);
		}

		public Vector3 GetOffset([In][IsReadOnly] ref Quaternion orientation, bool isLeftShoulderView, out Vector3 handPosition)
		{
			handPosition = default(Vector3);
			return default(Vector3);
		}

		public TripodDescription With(float distance)
		{
			return default(TripodDescription);
		}
	}
}
