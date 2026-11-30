using System;

namespace DevToDev.Core.Internal.Tools
{
	internal interface ICustomTimerTask
	{
		double DelayInSeconds { get; set; }

		void LaunchTask(Action action);

		bool IsTimeoutValid();

		void StopTask();
	}
}
