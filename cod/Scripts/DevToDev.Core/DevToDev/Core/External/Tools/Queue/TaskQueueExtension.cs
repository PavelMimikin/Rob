using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace DevToDev.Core.External.Tools.Queue
{
	internal static class TaskQueueExtension
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnqueueWithCallback_003Ed__3 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Func<Task> taskGenerator;

			public ITaskQueue taskQueue;

			public TaskPriority priority;

			private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnqueueWithCallback_003Ed__4<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public Func<T> taskGenerator;

			public ITaskQueue taskQueue;

			public TaskPriority priority;

			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CEnqueueWithCallback_003Ed__5<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public ITaskQueue taskQueue;

			public Func<Task<T>> taskGenerator;

			public TaskPriority priority;

			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void EnqueueWithoutCallback(this ITaskQueue taskQueue, Action action, TaskPriority priority = TaskPriority.Normal)
		{
		}

		public static void EnqueueWithoutCallback(this ITaskQueue taskQueue, Func<Task> taskGenerator, TaskPriority priority = TaskPriority.Normal)
		{
		}

		public static void EnqueueWithoutCallback<T>(this ITaskQueue taskQueue, Func<Task<T>> taskGenerator, TaskPriority priority = TaskPriority.Normal)
		{
		}

		[AsyncStateMachine(typeof(_003CEnqueueWithCallback_003Ed__3))]
		public static Task EnqueueWithCallback(this ITaskQueue taskQueue, Func<Task> taskGenerator, TaskPriority priority = TaskPriority.Normal)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CEnqueueWithCallback_003Ed__4<>))]
		public static Task<T> EnqueueWithCallback<T>(this ITaskQueue taskQueue, Func<T> taskGenerator, TaskPriority priority = TaskPriority.Normal)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CEnqueueWithCallback_003Ed__5<>))]
		public static Task<T> EnqueueWithCallback<T>(this ITaskQueue taskQueue, Func<Task<T>> taskGenerator, TaskPriority priority = TaskPriority.Normal)
		{
			return null;
		}
	}
}
