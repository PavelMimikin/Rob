using Models.Timeline;
using Models.Timeline.Data.Entity;

namespace Models.Utils.Timeline.Data;

public static class GrenadeTimelineDataExtensions
{
	public static readonly TimelineDelegates.Interpolation<GrenadeTimelineData> InterpolationFunc;

	private static void Interpolation(in GrenadeTimelineData from, in GrenadeTimelineData to, float t, out GrenadeTimelineData result)
	{
		result = default;
	}
}
