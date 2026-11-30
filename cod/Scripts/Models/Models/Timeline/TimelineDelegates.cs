using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline.Data.Internal;

namespace Models.Timeline
{
	public static class TimelineDelegates
	{
		public delegate void Interpolation<T>([In][IsReadOnly] ref T source, [In][IsReadOnly] ref T target, float t, out T result) where T : struct;

		public delegate void ErrorCorrectionInterpolation<T>([In][IsReadOnly] ref T errorData, [In][IsReadOnly] ref T correctData, float t, out T result) where T : struct;

		public delegate TimelineErrorType CalculateErrorType<T>([In][IsReadOnly] ref T first, [In][IsReadOnly] ref T second) where T : struct;

		public delegate PhysicsBodyTimelineData CastToPhysicsBodyData<T>([In][IsReadOnly] ref T data) where T : struct;
	}
}
