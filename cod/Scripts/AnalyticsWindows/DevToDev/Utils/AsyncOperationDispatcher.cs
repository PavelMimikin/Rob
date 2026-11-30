using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Dispatcher;
using UnityEngine;

namespace DevToDev.Utils
{
	internal class AsyncOperationDispatcher : MonoBehaviour, IMainThreadDispatcher
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInvokeInMainThread_003Ed__24<T> : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

			public Func<T> method;

			public AsyncOperationDispatcher _003C_003E4__this;

			private TaskAwaiter<T> _003C_003Eu__1;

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

		private const string GAMEOBJECT_NAME = "[devtodev_AsyncOperationDispatcher]";

		private static AsyncOperationDispatcher instance;

		private readonly ConcurrentQueue<Action> executionQueue;

		private static object lockObject;

		public static bool IsExist
		{
			get
			{
				return false;
			}
		}

		public static string ApplicationVersion { get; private set; }

		public static string Bundle { get; private set; }

		public static void TryToExecute(Action action)
		{
		}

		private static string GetApplicationVersion()
		{
			return null;
		}

		private static string GetBundle()
		{
			return null;
		}

		private void Awake()
		{
		}

		private void FixedUpdate()
		{
		}

		private void OnDestroy()
		{
		}

		internal static AsyncOperationDispatcher Instance()
		{
			return null;
		}

		internal static void EnsureCreated()
		{
		}

		internal void DispatchInMainThread(Action action)
		{
		}

		private void RunQueue()
		{
		}

		[AsyncStateMachine(typeof(_003CInvokeInMainThread_003Ed__24<>))]
		public Task<T> InvokeInMainThread<T>(Func<T> method)
		{
			return null;
		}
	}
}
