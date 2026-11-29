using System;
using System.Runtime.CompilerServices;

namespace Common.ReactCore;

public class Trigger : ITrigger, ICallTrigger
{
	[CompilerGenerated]
	private Action m_OnCall;

	public event Action OnCall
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

	public void Call()
	{
	}
}
public class Trigger<T> : ITrigger<T>, ICallTrigger<T>
{
	[CompilerGenerated]
	private Action<T> m_OnCall;

	public event Action<T> OnCall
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

	public void Call(T value)
	{
	}
}
public class Trigger<T1, T2> : ITrigger<T1, T2>, ICallTrigger<T1, T2>
{
	[CompilerGenerated]
	private Action<T1, T2> m_OnCall;

	public event Action<T1, T2> OnCall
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

	public void Call(T1 value1, T2 value2)
	{
	}
}
public class Trigger<T1, T2, T3> : ITrigger<T1, T2, T3>, ICallTrigger<T1, T2, T3>
{
	[CompilerGenerated]
	private Action<T1, T2, T3> m_OnCall;

	public event Action<T1, T2, T3> OnCall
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

	public void Call(T1 value1, T2 value2, T3 value3)
	{
	}
}
