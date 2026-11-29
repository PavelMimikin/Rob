using UnityEngine.Playables;

namespace UnityEngine.Timeline;

public class ActivationControlPlayable : PlayableBehaviour
{
	public enum PostPlaybackState
	{
		Active,
		Inactive,
		Revert
	}

	private enum InitialState
	{
		Unset,
		Active,
		Inactive
	}

	public GameObject gameObject;

	public PostPlaybackState postPlayback;

	private InitialState m_InitialState;

	public static ScriptPlayable<ActivationControlPlayable> Create(PlayableGraph graph, GameObject gameObject, PostPlaybackState postPlaybackState)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
	}

	public override void ProcessFrame(Playable playable, FrameData info, object userData)
	{
	}

	public override void OnGraphStart(Playable playable)
	{
	}

	public override void OnPlayableDestroy(Playable playable)
	{
	}
}
