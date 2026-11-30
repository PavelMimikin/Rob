using AK.Wwise;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class AkTimelineRtpcPlayable : PlayableAsset, ITimelineClipAsset
{
	public RTPC RTPC;

	public bool setGlobally;

	public AkTimelineRtpcPlayableBehaviour template;

	public TimelineClip owningClip { get; set; }

	ClipCaps ITimelineClipAsset.clipCaps
	{
		get
		{
			return ClipCaps.None;
		}
	}

	public void SetupClipDisplay()
	{
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default(Playable);
	}
}
