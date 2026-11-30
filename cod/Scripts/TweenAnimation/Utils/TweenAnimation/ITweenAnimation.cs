namespace Utils.TweenAnimation
{
	public interface ITweenAnimation
	{
		bool IsPlaying { get; }

		float Duration { get; }

		bool PingPong { get; }

		bool Loop { get; }

		bool PingPongReverted { get; }

		bool LoopReverted { get; }

		void Play();

		void PlayReversed();

		void Stop();

		void SetProgress(float progress);
	}
}
