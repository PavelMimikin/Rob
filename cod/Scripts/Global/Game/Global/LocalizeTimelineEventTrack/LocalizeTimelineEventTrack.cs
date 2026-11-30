using UnityEngine;
using UnityEngine.Timeline;

namespace Game.Global.LocalizeTimelineEventTrack
{
	[TrackColor(0.855f, 0.862f, 0.3f)]
	[TrackClipType(typeof(LocalizeTimelineEventClip))]
	[TrackBindingType(typeof(GameObject))]
	public class LocalizeTimelineEventTrack : TrackAsset
	{
	}
}
