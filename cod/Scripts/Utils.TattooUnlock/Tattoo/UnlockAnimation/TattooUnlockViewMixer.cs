using System.Collections.Generic;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tattoo.UnlockAnimation
{
	public class TattooUnlockViewMixer : PlayableBehaviour
	{
		private IEnumerable<TimelineClip> _clips;

		public void InitializeClips(IEnumerable<TimelineClip> clips)
		{
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}
	}
}
