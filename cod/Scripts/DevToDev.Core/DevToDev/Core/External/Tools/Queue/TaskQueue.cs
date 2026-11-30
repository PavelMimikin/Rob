using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.External.Tools.Queue
{
	internal sealed class TaskQueue : ITaskQueue, IReleasable
	{
		private Queue<Action> normalPriorityTaskQueue;

		private Queue<Action> hightPriorityTaskQueue;

		private object lockObject;

		private bool executing;

		private bool released;

		public void Release()
		{
		}

		public Task<T> Enqueue<T>(Func<Task<T>> task, TaskPriority priority)
		{
			return null;
		}

		private void FinishWithResultAndInvokeNext<T>(TaskCompletionSource<T> source, T result)
		{
		}

		private void TryInvokeNext()
		{
		}
	}
}
