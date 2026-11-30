using System.Collections.Generic;
using Cinemachine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tattoo.UnlockAnimation
{
	public class CinemachineDollyMixer : PlayableBehaviour
	{
		private IEnumerable<TimelineClip> _clips;

		private CinemachineTrackedDolly _trackedDolly;

		public void InitializeClips(IEnumerable<TimelineClip> clips)
		{
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}

		private void SetPathPosition(float normalizedValue)
		{
		}
	}
}
