using System.Runtime.CompilerServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Utils.Timeline.Data;

public static class HelicopterTimelineDataExtensions
{
	public static readonly TimelineDelegates.Interpolation<HelicopterTimelineData> InterpolationFunc;

	public static readonly TimelineDelegates.ErrorCorrectionInterpolation<HelicopterTimelineData> ErrorCorrectionInterpolationFunc;

	public static readonly TimelineDelegates.CastToPhysicsBodyData<HelicopterTimelineData> CastToPhysicsBodyDataFunc;

	private static void Interpolation(in HelicopterTimelineData from, in HelicopterTimelineData to, float t, out HelicopterTimelineData result)
	{
		result = default;
	}

	private static void ErrorCorrectionInterpolation(in HelicopterTimelineData errorData, in HelicopterTimelineData correctData, float t, out HelicopterTimelineData result)
	{
		result = default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static PhysicsBodyTimelineData CastToPhysicsBodyData(in HelicopterTimelineData data)
	{
		return default;
	}
}
