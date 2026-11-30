using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Timeline;
using Models.Timeline.Data.Entity;

namespace Models.Utils.Timeline.Data
{
	public static class GrenadeTimelineDataExtensions
	{
		public static readonly TimelineDelegates.Interpolation<GrenadeTimelineData> InterpolationFunc;

		private static void Interpolation([In][IsReadOnly] ref GrenadeTimelineData from, [In][IsReadOnly] ref GrenadeTimelineData to, float t, out GrenadeTimelineData result)
		{
			result = default(GrenadeTimelineData);
		}
	}
}
