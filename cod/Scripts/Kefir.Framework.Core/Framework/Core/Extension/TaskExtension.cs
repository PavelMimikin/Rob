using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Framework.Core.Extension
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public static class TaskExtension
	{
		private interface IForgetPolicy<T>
		{
			void Forget(Task<T> task);
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[System.Runtime.CompilerServices.NullableContext(0)]
		[IsReadOnly]
		private struct ForgetPolicy<T> : IForgetPolicy<T>
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			public void Forget(Task<T> task)
			{
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[System.Runtime.CompilerServices.NullableContext(0)]
		[IsReadOnly]
		private struct ForgetAndDisposePolicy<T> : IForgetPolicy<T> where T : IDisposable
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			public void Forget(Task<T> task)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003C_003CWaitAsync_003Eg__WaitWithCancellationTokenAsync_007C7_0_003Ed<T, TPolicy> : IAsyncStateMachine where TPolicy : struct, IForgetPolicy<T>
		{
			public int _003C_003E1__state;

			[System.Runtime.CompilerServices.Nullable(0)]
			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public CancellationToken cancellationToken;

			[System.Runtime.CompilerServices.Nullable(0)]
			public Task<T> task;

			private CancellationTokenRegistration _003C_003E7__wrap1;

			[System.Runtime.CompilerServices.Nullable(0)]
			private object _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			[System.Runtime.CompilerServices.Nullable(0)]
			private Task _003CcancelTask_003E5__5;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter _003C_003Eu__1;

			private ValueTaskAwaiter _003C_003Eu__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__3;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003C_003CWaitAsync_003Eg__WaitWithTimeoutAsync_007C6_0_003Ed<T, TPolicy> : IAsyncStateMachine where TPolicy : struct, IForgetPolicy<T>
		{
			public int _003C_003E1__state;

			[System.Runtime.CompilerServices.Nullable(0)]
			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public TimeSpan timeout;

			[System.Runtime.CompilerServices.Nullable(0)]
			public Task<T> task;

			[System.Runtime.CompilerServices.Nullable(0)]
			private CancellationTokenSource _003CcancellationTokenSource_003E5__2;

			[System.Runtime.CompilerServices.Nullable(0)]
			private Task _003CtimeoutTask_003E5__3;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter _003C_003Eu__1;

			[System.Runtime.CompilerServices.Nullable(0)]
			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter _003C_003Eu__2;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine([System.Runtime.CompilerServices.Nullable(0)] IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void Forget(this Task task)
		{
		}

		public static void ForgetAndDispose<T>(this Task<T> task) where T : IDisposable
		{
		}

		public static Task<T> WaitAsync<T>(this Task<T> task, TimeSpan timeout)
		{
			return null;
		}

		public static Task<T> WaitAsync<T>(this Task<T> task, CancellationToken cancellationToken)
		{
			return null;
		}

		public static Task<T> WaitOrDisposeAsync<T>(this Task<T> task, TimeSpan timeout) where T : IDisposable
		{
			return null;
		}

		public static Task<T> WaitOrDisposeAsync<T>(this Task<T> task, CancellationToken cancellationToken) where T : IDisposable
		{
			return null;
		}

		private static Task<T> WaitAsync<T, TPolicy>(Task<T> task, TimeSpan timeout) where TPolicy : struct, IForgetPolicy<T>
		{
			return null;
		}

		private static Task<T> WaitAsync<T, TPolicy>(Task<T> task, CancellationToken cancellationToken) where TPolicy : struct, IForgetPolicy<T>
		{
			return null;
		}
	}
}
