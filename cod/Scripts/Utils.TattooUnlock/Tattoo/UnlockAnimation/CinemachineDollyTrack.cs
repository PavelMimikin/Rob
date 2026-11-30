using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tattoo.UnlockAnimation
{
	[TrackColor(0.53f, 0f, 0.08f)]
	[TrackBindingType(typeof(CinemachineVirtualCamera), TrackBindingFlags.None)]
	[TrackClipType(typeof(CinemachineDollyClip))]
	public class CinemachineDollyTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Playable);
		}
	}
}
