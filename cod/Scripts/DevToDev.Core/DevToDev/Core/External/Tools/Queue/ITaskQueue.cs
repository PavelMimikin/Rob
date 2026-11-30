using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.External.Tools.Queue
{
	internal interface ITaskQueue : IReleasable
	{
		Task<T> Enqueue<T>(Func<Task<T>> task, TaskPriority priority);
	}
}
