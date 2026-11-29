using Models.Timeline;
using Models.Timeline.Data.Entity;

namespace Models.Utils.Timeline.Data;

public static class KinematicObjectsControllerTimelineDataExtensions
{
	public static readonly TimelineDelegates.Interpolation<KinematicObjectsControllerTimelineData> InterpolationFunc;

	private static void Interpolation(in KinematicObjectsControllerTimelineData from, in KinematicObjectsControllerTimelineData to, float t, out KinematicObjectsControllerTimelineData result)
	{
		result = default;
	}
}
