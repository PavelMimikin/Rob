using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Prediction
{
	public static class TimelineDataClientExtensions
	{
		public static readonly TimelineDelegates.CalculateErrorType<CarTimelineTickData> CalculateErrorTypeForCarTickFunc;

		public static readonly TimelineDelegates.CalculateErrorType<CarTimelineSubTickData> CalculateErrorTypeForCarSubTickFunc;

		public static readonly TimelineDelegates.CalculateErrorType<HelicopterTimelineData> CalculateErrorTypeForHelicopterFunc;

		private static TimelineErrorType CalculateErrorTypeForCarTick([In][IsReadOnly] ref CarTimelineTickData first, [In][IsReadOnly] ref CarTimelineTickData second)
		{
			return TimelineErrorType.Small;
		}

		private static TimelineErrorType CalculateErrorTypeForCarSubTick([In][IsReadOnly] ref CarTimelineSubTickData first, [In][IsReadOnly] ref CarTimelineSubTickData second)
		{
			return TimelineErrorType.Small;
		}

		private static TimelineErrorType CalculateErrorTypeForHelicopter([In][IsReadOnly] ref HelicopterTimelineData first, [In][IsReadOnly] ref HelicopterTimelineData second)
		{
			return TimelineErrorType.Small;
		}

		private static TimelineErrorType CalculateErrorTypeForPhysicsBody([In][IsReadOnly] ref PhysicsBodyTimelineData firstPhysicsBodyData, [In][IsReadOnly] ref PhysicsBodyTimelineData secondPhysicsBodyData)
		{
			return TimelineErrorType.Small;
		}
	}
}
