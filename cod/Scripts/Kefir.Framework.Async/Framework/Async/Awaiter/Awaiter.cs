using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace Framework.Async.Awaiter
{
	[NullableContext(1)]
	[Nullable(0)]
	public class Awaiter<T> : IAwaiter<T>, INotifyCompletion, IDeferred<T>
	{
		[Nullable(2)]
		private Action _continuation;

		private bool _isCompleted;

		[Nullable(2)]
		private T _result;

		[Nullable(2)]
		private ExceptionDispatchInfo _exceptionInfo;

		public bool IsCompleted
		{
			get
			{
				return false;
			}
		}

		public void OnCompleted(Action continuation)
		{
		}

		public T GetResult()
		{
			return default(T);
		}

		public IAwaiter<T> GetAwaiter()
		{
			return null;
		}

		public void ThrowException(Exception exception)
		{
		}

		public void Complete(T result)
		{
		}

		private void Continue()
		{
		}
	}
}
