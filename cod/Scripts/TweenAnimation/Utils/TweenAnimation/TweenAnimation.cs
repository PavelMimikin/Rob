using UnityEngine;

namespace Utils.TweenAnimation
{
	public abstract class TweenAnimation : MonoBehaviour, ITweenAnimation
	{
		public const int MaxProgress = 1;

		public const int MinProgress = 0;

		[SerializeField]
		private bool _autoPlay;

		[SerializeField]
		public AnimationCurve _curve;

		private bool _isReverted;

		private float _progress;

		private float _currentTime;

		public float Duration
		{
			get
			{
				return 0f;
			}
		}

		public bool PingPong
		{
			get
			{
				return false;
			}
		}

		public bool Loop
		{
			get
			{
				return false;
			}
		}

		public bool PingPongReverted
		{
			get
			{
				return false;
			}
		}

		public bool LoopReverted
		{
			get
			{
				return false;
			}
		}

		public bool IsPlaying { get; private set; }

		public void Play()
		{
		}

		private void PlayFromTime(float time)
		{
		}

		public void PlayReversed()
		{
		}

		private void PlayReversedFromTime(float time)
		{
		}

		public void Stop()
		{
		}

		public void SetProgress(float progress)
		{
		}

		public float GetCurrentPlaybackTime()
		{
			return 0f;
		}

		protected virtual void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void LateUpdate()
		{
		}

		protected float GetLerpParam(float progress)
		{
			return 0f;
		}

		protected abstract void SetAnimationProgress(float progress);

		protected virtual void OnDestroy()
		{
		}

		public static void UpdateByTime(ITweenAnimation animation, float deltaTime, ref bool isReverted, ref float progress)
		{
		}
	}
}
