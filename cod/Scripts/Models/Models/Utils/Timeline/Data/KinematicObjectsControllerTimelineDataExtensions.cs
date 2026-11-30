using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;

namespace Models.Utils.Timeline.Data
{
	public static class KinematicObjectsControllerTimelineDataExtensions
	{
		public static readonly TimelineDelegates.Interpolation<KinematicObjectsControllerTimelineData> InterpolationFunc;

		private static void Interpolation([In][IsReadOnly] ref KinematicObjectsControllerTimelineData from, [In][IsReadOnly] ref KinematicObjectsControllerTimelineData to, float t, out KinematicObjectsControllerTimelineData result)
		{
			result = default(KinematicObjectsControllerTimelineData);
		}
	}
}
