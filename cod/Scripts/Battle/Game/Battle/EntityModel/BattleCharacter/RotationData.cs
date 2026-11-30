using System.Numerics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	[IsReadOnly]
	public struct RotationData
	{
		[CompilerGenerated]
		private readonly Quaternion _003CRotation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTs_003Ek__BackingField;

		public Quaternion Rotation
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CRotation_003Ek__BackingField;
			}
		}

		public long Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
			}
		}

		public RotationData(Vector3 direction, long ts)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			_003CRotation_003Ek__BackingField = default(Quaternion);
			_003CTs_003Ek__BackingField = 0L;
		}

		public RotationData(Quaternion rotation, long ts)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			_003CRotation_003Ek__BackingField = default(Quaternion);
			_003CTs_003Ek__BackingField = 0L;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(RotationData other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static RotationData Interpolate(RotationData from, RotationData to, long ts)
		{
			return default(RotationData);
		}

		public static RotationData WithNewTs(RotationData source, long ts)
		{
			return default(RotationData);
		}

		private static float GetDt(long start, long end, long ts)
		{
			return 0f;
		}
	}
}
