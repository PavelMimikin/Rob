using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Framework.Core.Extension;

public static class TaskExtension
{
	private interface IForgetPolicy<T> where T : notnull
	{
		void Forget(Task<T> task);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private readonly struct ForgetPolicy<T> : IForgetPolicy<T>
	{
		public void Forget(Task<T> task)
		{
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private readonly struct ForgetAndDisposePolicy<T> : IForgetPolicy<T> where T : IDisposable
	{
		public void Forget(Task<T> task)
		{
		}
	}

	public static void Forget(this Task task)
	{
	}

	public static void ForgetAndDispose<T>(this Task<T> task) where T : notnull, IDisposable
	{
	}

	public static Task<T> WaitAsync<T>(this Task<T> task, TimeSpan timeout) where T : notnull
	{
		return null;
	}

	public static Task<T> WaitAsync<T>(this Task<T> task, CancellationToken cancellationToken) where T : notnull
	{
		return null;
	}

	public static Task<T> WaitOrDisposeAsync<T>(this Task<T> task, TimeSpan timeout) where T : notnull, IDisposable
	{
		return null;
	}

	public static Task<T> WaitOrDisposeAsync<T>(this Task<T> task, CancellationToken cancellationToken) where T : notnull, IDisposable
	{
		return null;
	}

	private static Task<T> WaitAsync<T, TPolicy>(Task<T> task, TimeSpan timeout) where T : notnull where TPolicy : struct, IForgetPolicy<T>
	{
		return null;
	}

	private static Task<T> WaitAsync<T, TPolicy>(Task<T> task, CancellationToken cancellationToken) where T : notnull where TPolicy : struct, IForgetPolicy<T>
	{
		return null;
	}
}
