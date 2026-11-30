using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface ITimerService : IReleasable
	{
		bool IsEnable { get; }

		event Func<Task> OnAliveTimerTick;

		event Func<Task> OnCurrencyAccrualTimerTick;

		event Func<Task> OnRequestTimerTick;

		event Func<Task> OnActivityTimerTick;

		void StartAllTimers();

		void StopAllTimers();

		void ResetAllTimers();

		void UpdateTimersConfiguration();

		void ResetAliveTimer();

		void ResetCurrencyAccrualsTimer();

		void ResetRequestTimer();

		void ResetActivityTimer();
	}
}
