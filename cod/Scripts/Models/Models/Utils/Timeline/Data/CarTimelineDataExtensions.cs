using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Utils.Timeline.Data
{
	public static class CarTimelineDataExtensions
	{
		public static readonly TimelineDelegates.Interpolation<CarTimelineTickData> TickInterpolationFunc;

		public static readonly TimelineDelegates.ErrorCorrectionInterpolation<CarTimelineTickData> ErrorCorrectionTickInterpolationFunc;

		public static readonly TimelineDelegates.Interpolation<CarTimelineSubTickData> SubTickInterpolationFunc;

		public static readonly TimelineDelegates.ErrorCorrectionInterpolation<CarTimelineSubTickData> ErrorCorrectionSubTickInterpolationFunc;

		public static readonly TimelineDelegates.CastToPhysicsBodyData<CarTimelineSubTickData> CastToPhysicsBodyDataFunc;

		private static void TickInterpolation([In][IsReadOnly] ref CarTimelineTickData from, [In][IsReadOnly] ref CarTimelineTickData to, float t, out CarTimelineTickData result)
		{
			result = default(CarTimelineTickData);
		}

		private static void WheelTickInterpolation([In][IsReadOnly] ref CarWheelTimelineTickData from, [In][IsReadOnly] ref CarWheelTimelineTickData to, float t, out CarWheelTimelineTickData result)
		{
			result = default(CarWheelTimelineTickData);
		}

		private static void SubTickInterpolation([In][IsReadOnly] ref CarTimelineSubTickData from, [In][IsReadOnly] ref CarTimelineSubTickData to, float t, out CarTimelineSubTickData result)
		{
			result = default(CarTimelineSubTickData);
		}

		private static void ErrorCorrectionTickInterpolation([In][IsReadOnly] ref CarTimelineTickData errorData, [In][IsReadOnly] ref CarTimelineTickData correctData, float t, out CarTimelineTickData result)
		{
			result = default(CarTimelineTickData);
		}

		private static void WheelErrorCorrectionTickInterpolation([In][IsReadOnly] ref CarWheelTimelineTickData errorData, [In][IsReadOnly] ref CarWheelTimelineTickData correctData, float t, out CarWheelTimelineTickData result)
		{
			result = default(CarWheelTimelineTickData);
		}

		private static void ErrorCorrectionSubTickInterpolation([In][IsReadOnly] ref CarTimelineSubTickData errorData, [In][IsReadOnly] ref CarTimelineSubTickData correctData, float t, out CarTimelineSubTickData result)
		{
			result = default(CarTimelineSubTickData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static PhysicsBodyTimelineData CastToPhysicsBodyData([In][IsReadOnly] ref CarTimelineSubTickData data)
		{
			return default(PhysicsBodyTimelineData);
		}
	}
}
