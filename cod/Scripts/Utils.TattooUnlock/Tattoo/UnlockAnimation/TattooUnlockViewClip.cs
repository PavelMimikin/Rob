using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Tattoo.UnlockAnimation
{
	public class TattooUnlockViewClip : PlayableAsset, ITimelineClipAsset
	{
		public float MinProgress;

		public float MaxProgress;

		public AnimationCurve ProgressCurve;

		public ClipCaps clipCaps
		{
			get
			{
				return ClipCaps.None;
			}
		}

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Playable);
		}
	}
}
