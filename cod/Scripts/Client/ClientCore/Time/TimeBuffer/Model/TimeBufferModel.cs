using System.Runtime.CompilerServices;
using ClientCore.Utils.AverageValue;
using Framework.Core.Now;

namespace ClientCore.Time.TimeBuffer.Model
{
	public class TimeBufferModel : ITimeBufferModel
	{
		private readonly long _startBufferSize;

		private readonly IAverageValue _times;

		[CompilerGenerated]
		private readonly long _003CTargetTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CStep_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CMinBufferSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CMaxBufferSize_003Ek__BackingField;

		public long TargetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CTargetTime_003Ek__BackingField;
			}
		}

		public long Step
		{
			[CompilerGenerated]
			get
			{
				return _003CStep_003Ek__BackingField;
			}
		}

		public long MinBufferSize
		{
			[CompilerGenerated]
			get
			{
				return _003CMinBufferSize_003Ek__BackingField;
			}
		}

		public long MaxBufferSize
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxBufferSize_003Ek__BackingField;
			}
		}

		public long BufferSize { get; set; }

		public long RecalcTs { get; set; }

		public float AverageTime
		{
			get
			{
				return 0f;
			}
		}

		public TimeBufferModel(INow now, long targetTime, long minBufferSize, long maxBufferSize, long step, long startBufferSize, long recalcPeriod)
		{
		}

		public void AddTime(int time)
		{
		}

		public void Reset()
		{
		}

		public bool TryGetAverageTime(out float averageTime)
		{
			averageTime = default(float);
			return false;
		}

		public float GetDeviation(float averageTime)
		{
			return 0f;
		}
	}
}
