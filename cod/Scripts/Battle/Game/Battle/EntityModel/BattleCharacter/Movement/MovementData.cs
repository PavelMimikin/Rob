using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Movement
{
	[IsReadOnly]
	public struct MovementData
	{
		[CompilerGenerated]
		private readonly float _003CX_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CY_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CZ_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVx_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CVz_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CDt_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTs_003Ek__BackingField;

		public float X
		{
			[CompilerGenerated]
			get
			{
				return _003CX_003Ek__BackingField;
			}
		}

		public float Y
		{
			[CompilerGenerated]
			get
			{
				return _003CY_003Ek__BackingField;
			}
		}

		public float Z
		{
			[CompilerGenerated]
			get
			{
				return _003CZ_003Ek__BackingField;
			}
		}

		public float Vx
		{
			[CompilerGenerated]
			get
			{
				return _003CVx_003Ek__BackingField;
			}
		}

		public float Vz
		{
			[CompilerGenerated]
			get
			{
				return _003CVz_003Ek__BackingField;
			}
		}

		public long Dt
		{
			[CompilerGenerated]
			get
			{
				return _003CDt_003Ek__BackingField;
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

		public MovementData(float x, float y, float z, float vX, float vZ, long dt, long ts)
		{
			_003CX_003Ek__BackingField = 0f;
			_003CY_003Ek__BackingField = 0f;
			_003CZ_003Ek__BackingField = 0f;
			_003CVx_003Ek__BackingField = 0f;
			_003CVz_003Ek__BackingField = 0f;
			_003CDt_003Ek__BackingField = 0L;
			_003CTs_003Ek__BackingField = 0L;
		}

		private static float GetDt(long start, long end, long ts)
		{
			return 0f;
		}

		public static MovementData Lerp(MovementData from, MovementData to, long ts)
		{
			return default(MovementData);
		}

		public static MovementData LerpInto(MovementData to, long ts)
		{
			return default(MovementData);
		}

		public override string ToString()
		{
			return null;
		}

		public Vector3 ToVector3()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
