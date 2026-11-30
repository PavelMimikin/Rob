using UnityEngine;
using UnityEngine.Playables;

namespace Game.Global.LocalizeTimelineEventTrack
{
	public class LocalizeTimelineEventBehaviour : PlayableBehaviour
	{
		public LocalizeTimelineEventClip Clip;

		public bool StopEventAtClipEnd;

		private GameObject _emitter;

		private bool _postRequested;

		private uint _playingId;

		private AkCallbackManager.EventCallback _eventCallback;

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		public override void OnPlayableDestroy(Playable playable)
		{
		}

		private void PostEvent()
		{
		}

		private void StopEvent()
		{
		}

		private void OnEventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo)
		{
		}

		private void ResetPlayingId()
		{
		}
	}
}
