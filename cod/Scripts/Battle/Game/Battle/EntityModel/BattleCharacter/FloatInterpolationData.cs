using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.BattleCharacter
{
	[IsReadOnly]
	public struct FloatInterpolationData
	{
		[CompilerGenerated]
		private readonly float _003CData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CTs_003Ek__BackingField;

		public float Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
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

		public FloatInterpolationData(float data, long ts)
		{
			_003CData_003Ek__BackingField = 0f;
			_003CTs_003Ek__BackingField = 0L;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public bool Equals(FloatInterpolationData other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public static FloatInterpolationData Interpolate(FloatInterpolationData from, FloatInterpolationData to, long ts)
		{
			return default(FloatInterpolationData);
		}

		public static FloatInterpolationData WithNewTs(FloatInterpolationData source, long ts)
		{
			return default(FloatInterpolationData);
		}

		private static float GetDt(long start, long end, long ts)
		{
			return 0f;
		}
	}
}
