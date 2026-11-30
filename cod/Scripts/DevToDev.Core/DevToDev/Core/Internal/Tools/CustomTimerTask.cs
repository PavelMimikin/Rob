using System;
using System.Timers;

namespace DevToDev.Core.Internal.Tools
{
	internal class CustomTimerTask : ICustomTimerTask
	{
		private double delayInSeconds;

		private long? startTimetamp;

		private Timer timer;

		private Action task;

		private bool isStopped;

		public double DelayInSeconds
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public CustomTimerTask(double delayInSeconds)
		{
		}

		~CustomTimerTask()
		{
		}

		public bool IsTimeoutValid()
		{
			return false;
		}

		public void LaunchTask(Action task)
		{
		}

		public void StopTask()
		{
		}

		private void OnTimerElapsed(object sender, ElapsedEventArgs e)
		{
		}
	}
}
