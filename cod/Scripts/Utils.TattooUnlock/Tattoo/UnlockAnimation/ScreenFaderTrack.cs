using Game.Battle.Cinematic;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Tattoo.UnlockAnimation
{
	[TrackBindingType(typeof(Image))]
	[TrackClipType(typeof(ScreenFaderClip))]
	public class ScreenFaderTrack : TrackAsset, IScreenFaderTrack
	{
	}
}
