using Models.Timeline.Data.Internal;

namespace Models.Timeline;

public static class TimelineDelegates
{
	public delegate void Interpolation<T>(in T source, in T target, float t, out T result) where T : struct;

	public delegate void ErrorCorrectionInterpolation<T>(in T errorData, in T correctData, float t, out T result) where T : struct;

	public delegate TimelineErrorType CalculateErrorType<T>(in T first, in T second) where T : struct;

	public delegate PhysicsBodyTimelineData CastToPhysicsBodyData<T>(in T data) where T : struct;
}
