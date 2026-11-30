using System;

namespace Common.ReactCore
{
	public interface ITrigger
	{
		event Action OnCall;
	}
	public interface ITrigger<out T>
	{
		event Action<T> OnCall;
	}
	public interface ITrigger<out T1, out T2>
	{
		event Action<T1, T2> OnCall;
	}
	public interface ITrigger<out T1, out T2, out T3>
	{
		event Action<T1, T2, T3> OnCall;
	}
}
