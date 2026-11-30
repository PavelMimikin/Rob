using Game.Global.Tattoo.Dialog;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tattoo.UnlockAnimation
{
	[TrackColor(0.05f, 0.05f, 0.15f)]
	[TrackBindingType(typeof(TattooUnlockSceneView))]
	[TrackClipType(typeof(TattooUnlockViewClip))]
	public class TattooUnlockViewTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Playable);
		}
	}
}
