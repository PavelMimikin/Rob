using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Game.Global.LocalizeTimelineEventTrack
{
	public class LocalizeTimelineEventClip : PlayableAsset, ITimelineClipAsset
	{
		[SerializeField]
		private Event _defaultEvent;

		[SerializeField]
		private List<LocalizeTimelineEventEntry> _localizedEvents;

		[SerializeField]
		private bool _stopEventAtClipEnd;

		public ClipCaps clipCaps
		{
			get
			{
				return ClipCaps.None;
			}
		}

		public override double duration
		{
			get
			{
				return 0.0;
			}
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Playable);
		}

		public Event GetEvent()
		{
			return null;
		}
	}
}
