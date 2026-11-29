using System.Runtime.CompilerServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Utils.Timeline.Data;

public static class CarTimelineDataExtensions
{
	public static readonly TimelineDelegates.Interpolation<CarTimelineTickData> TickInterpolationFunc;

	public static readonly TimelineDelegates.ErrorCorrectionInterpolation<CarTimelineTickData> ErrorCorrectionTickInterpolationFunc;

	public static readonly TimelineDelegates.Interpolation<CarTimelineSubTickData> SubTickInterpolationFunc;

	public static readonly TimelineDelegates.ErrorCorrectionInterpolation<CarTimelineSubTickData> ErrorCorrectionSubTickInterpolationFunc;

	public static readonly TimelineDelegates.CastToPhysicsBodyData<CarTimelineSubTickData> CastToPhysicsBodyDataFunc;

	private static void TickInterpolation(in CarTimelineTickData from, in CarTimelineTickData to, float t, out CarTimelineTickData result)
	{
		result = default;
	}

	private static void WheelTickInterpolation(in CarWheelTimelineTickData from, in CarWheelTimelineTickData to, float t, out CarWheelTimelineTickData result)
	{
		result = default;
	}

	private static void SubTickInterpolation(in CarTimelineSubTickData from, in CarTimelineSubTickData to, float t, out CarTimelineSubTickData result)
	{
		result = default;
	}

	private static void ErrorCorrectionTickInterpolation(in CarTimelineTickData errorData, in CarTimelineTickData correctData, float t, out CarTimelineTickData result)
	{
		result = default;
	}

	private static void WheelErrorCorrectionTickInterpolation(in CarWheelTimelineTickData errorData, in CarWheelTimelineTickData correctData, float t, out CarWheelTimelineTickData result)
	{
		result = default;
	}

	private static void ErrorCorrectionSubTickInterpolation(in CarTimelineSubTickData errorData, in CarTimelineSubTickData correctData, float t, out CarTimelineSubTickData result)
	{
		result = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static PhysicsBodyTimelineData CastToPhysicsBodyData(in CarTimelineSubTickData data)
	{
		return default;
	}
}
