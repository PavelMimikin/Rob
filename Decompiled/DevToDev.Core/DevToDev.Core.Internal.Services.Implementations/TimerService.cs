using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Timers;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Managers;

namespace DevToDev.Core.Internal.Services.Implementations;

internal class TimerService : ITimerService, IReleasable
{
	private IStateManager stateManager;

	private ITaskQueue mainTaskQueue;

	private Timer aliveTimer;

	private Timer currencyAccrualTimer;

	private Timer requestTimer;

	private Timer activityTimer;

	[CompilerGenerated]
	private Func<Task> m_OnAliveTimerTick;

	[CompilerGenerated]
	private Func<Task> m_OnCurrencyAccrualTimerTick;

	[CompilerGenerated]
	private Func<Task> m_OnRequestTimerTick;

	[CompilerGenerated]
	private Func<Task> m_OnActivityTimerTick;

	public bool IsEnable { get; private set; }

	public event Func<Task> OnAliveTimerTick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Func<Task> OnCurrencyAccrualTimerTick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Func<Task> OnRequestTimerTick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Func<Task> OnActivityTimerTick
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public TimerService(IStateManager stateManager, ITaskQueue mainTaskQueue)
	{
	}

	public void Release()
	{
	}

	public void StartAllTimers()
	{
	}

	public void StopAllTimers()
	{
	}

	public void ResetAllTimers()
	{
	}

	public void UpdateTimersConfiguration()
	{
	}

	public void ResetAliveTimer()
	{
	}

	public void ResetCurrencyAccrualsTimer()
	{
	}

	public void ResetRequestTimer()
	{
	}

	public void ResetActivityTimer()
	{
	}

	private void AssertThatTimersAreEnable()
	{
	}

	private void AssertThatTimersAreNotEnable()
	{
	}

	private void AliveTimerTickEventHandler(object sender, ElapsedEventArgs args)
	{
	}

	private void CurrencyAccrualTimerTickEventHandler(object sender, ElapsedEventArgs args)
	{
	}

	private void RequestTimerTickEventHandler(object sender, ElapsedEventArgs args)
	{
	}

	private void ActivityTimerTickEventHandler(object sender, ElapsedEventArgs args)
	{
	}
}
