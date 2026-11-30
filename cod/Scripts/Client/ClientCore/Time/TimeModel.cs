using System.Runtime.CompilerServices;
using ClientCore.Time.TimeBuffer.Model;
using ClientCore.Time.TimeInitArgsModel;
using ClientCore.Time.TimeInputEventsModel;
using ClientCore.Time.TimeUpdateEventsModel;
using ClientCore.Utils.SmoothValue;
using Framework.Core.Now;

namespace ClientCore.Time
{
	public class TimeModel
	{
		public const float ValueInTimeChangeSpeed = 0.5f;

		public const long EmptyInputTickIndex = -1L;

		[CompilerGenerated]
		private readonly int _003CServerTickPeriod_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientServerShiftModel _003CShiftModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimeInitArgsModel _003CInitArgsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimeUpdateEventsModel _003CUpdateEventsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimeInputEventsModel _003CInputEventsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimeBufferModel _003CInputTimeBufferModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITimeBufferModel _003CUpdateTimeBufferModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISmoothValue _003CRttSmoothValue_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISetNow _003CServerNow_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISetNow _003CSimulatedNow_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ISetNow _003CPlayerNow_003Ek__BackingField;

		public int ServerTickPeriod
		{
			[CompilerGenerated]
			get
			{
				return _003CServerTickPeriod_003Ek__BackingField;
			}
		}

		public ClientServerShiftModel ShiftModel
		{
			[CompilerGenerated]
			get
			{
				return _003CShiftModel_003Ek__BackingField;
			}
		}

		public ITimeInitArgsModel InitArgsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitArgsModel_003Ek__BackingField;
			}
		}

		public ITimeUpdateEventsModel UpdateEventsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdateEventsModel_003Ek__BackingField;
			}
		}

		public ITimeInputEventsModel InputEventsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInputEventsModel_003Ek__BackingField;
			}
		}

		public ITimeBufferModel InputTimeBufferModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInputTimeBufferModel_003Ek__BackingField;
			}
		}

		public ITimeBufferModel UpdateTimeBufferModel
		{
			[CompilerGenerated]
			get
			{
				return _003CUpdateTimeBufferModel_003Ek__BackingField;
			}
		}

		public ISmoothValue RttSmoothValue
		{
			[CompilerGenerated]
			get
			{
				return _003CRttSmoothValue_003Ek__BackingField;
			}
		}

		public long ServerStartTs { get; set; }

		public ISetNow ServerNow
		{
			[CompilerGenerated]
			get
			{
				return _003CServerNow_003Ek__BackingField;
			}
		}

		public ISetNow SimulatedNow
		{
			[CompilerGenerated]
			get
			{
				return _003CSimulatedNow_003Ek__BackingField;
			}
		}

		public ISetNow PlayerNow
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerNow_003Ek__BackingField;
			}
		}

		public long PlayerTickIndex
		{
			get
			{
				return 0L;
			}
		}

		public long SimulatedTickIndex
		{
			get
			{
				return 0L;
			}
		}

		public long LastServerUpdateTs { get; set; }

		public long LastGuaranteedDeliveredInputTick { get; set; }

		public long LastPlayerTickIndex { get; set; }

		public bool IsNewPlayerTick { get; set; }

		public TimeModel(INow now, int serverTickPeriod)
		{
		}

		public long GetTickStartTs(long tickIndex)
		{
			return 0L;
		}

		public long GetTickIndexByTs(long ts)
		{
			return 0L;
		}

		public long GetIndexRollback()
		{
			return 0L;
		}
	}
}
