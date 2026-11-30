using System;
using System.Diagnostics;

namespace Game.Global.Analytics.Tpm
{
	public sealed class TpmEkProbeRunner
	{
		private const string ThreadName = "TpmEkProbe";

		private readonly TpmEkProbe _probe;

		private readonly TimeSpan _timeout;

		private readonly TpmEkProbeProgress _progress;

		private readonly Stopwatch _stopwatch;

		private TpmEkProbeResult _completedResult;

		private bool _wasStarted;

		private bool _wasFinished;

		public TpmEkProbeRunner(TpmEkProbe probe, TimeSpan timeout)
		{
		}

		public void Start()
		{
		}

		public bool TryFinish(out TpmEkProbeResult result)
		{
			result = null;
			return false;
		}

		private void RunProbe()
		{
		}

		private TpmEkProbeResult RunProbeWithoutCrashingThread()
		{
			return null;
		}
	}
}
