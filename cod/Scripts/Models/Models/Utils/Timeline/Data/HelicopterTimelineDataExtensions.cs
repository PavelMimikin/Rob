using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Utils.Timeline.Data
{
	public static class HelicopterTimelineDataExtensions
	{
		public static readonly TimelineDelegates.Interpolation<HelicopterTimelineData> InterpolationFunc;

		public static readonly TimelineDelegates.ErrorCorrectionInterpolation<HelicopterTimelineData> ErrorCorrectionInterpolationFunc;

		public static readonly TimelineDelegates.CastToPhysicsBodyData<HelicopterTimelineData> CastToPhysicsBodyDataFunc;

		private static void Interpolation([In][IsReadOnly] ref HelicopterTimelineData from, [In][IsReadOnly] ref HelicopterTimelineData to, float t, out HelicopterTimelineData result)
		{
			result = default(HelicopterTimelineData);
		}

		private static void ErrorCorrectionInterpolation([In][IsReadOnly] ref HelicopterTimelineData errorData, [In][IsReadOnly] ref HelicopterTimelineData correctData, float t, out HelicopterTimelineData result)
		{
			result = default(HelicopterTimelineData);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static PhysicsBodyTimelineData CastToPhysicsBodyData([In][IsReadOnly] ref HelicopterTimelineData data)
		{
			return default(PhysicsBodyTimelineData);
		}
	}
}
