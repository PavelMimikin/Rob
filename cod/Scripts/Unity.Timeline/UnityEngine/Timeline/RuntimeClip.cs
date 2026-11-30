using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class RuntimeClip : RuntimeClipBase
	{
		private TimelineClip m_Clip;

		private Playable m_Playable;

		private Playable m_ParentMixer;

		public override double start
		{
			get
			{
				return 0.0;
			}
		}

		public override double duration
		{
			get
			{
				return 0.0;
			}
		}

		public TimelineClip clip
		{
			get
			{
				return null;
			}
		}

		public Playable mixer
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Playable);
			}
		}

		public Playable playable
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Playable);
			}
		}

		public override bool enable
		{
			set
			{
			}
		}

		public RuntimeClip(TimelineClip clip, Playable clipPlayable, Playable parentMixer)
		{
		}

		private void Create(TimelineClip clip, Playable clipPlayable, Playable parentMixer)
		{
		}

		public void SetTime(double time)
		{
		}

		public void SetDuration(double duration)
		{
		}

		public override void EvaluateAt(double localTime, FrameData frameData)
		{
		}

		public override void DisableAt(double localTime, double rootDuration, FrameData frameData)
		{
		}
	}
}
