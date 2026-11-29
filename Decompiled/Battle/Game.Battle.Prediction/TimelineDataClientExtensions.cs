using Models.Timeline;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Prediction;

public static class TimelineDataClientExtensions
{
	public static readonly TimelineDelegates.CalculateErrorType<CarTimelineTickData> CalculateErrorTypeForCarTickFunc;

	public static readonly TimelineDelegates.CalculateErrorType<CarTimelineSubTickData> CalculateErrorTypeForCarSubTickFunc;

	public static readonly TimelineDelegates.CalculateErrorType<HelicopterTimelineData> CalculateErrorTypeForHelicopterFunc;

	private static TimelineErrorType CalculateErrorTypeForCarTick(in CarTimelineTickData first, in CarTimelineTickData second)
	{
		return TimelineErrorType.Small;
	}

	private static TimelineErrorType CalculateErrorTypeForCarSubTick(in CarTimelineSubTickData first, in CarTimelineSubTickData second)
	{
		return TimelineErrorType.Small;
	}

	private static TimelineErrorType CalculateErrorTypeForHelicopter(in HelicopterTimelineData first, in HelicopterTimelineData second)
	{
		return TimelineErrorType.Small;
	}

	private static TimelineErrorType CalculateErrorTypeForPhysicsBody(in PhysicsBodyTimelineData firstPhysicsBodyData, in PhysicsBodyTimelineData secondPhysicsBodyData)
	{
		return TimelineErrorType.Small;
	}
}
