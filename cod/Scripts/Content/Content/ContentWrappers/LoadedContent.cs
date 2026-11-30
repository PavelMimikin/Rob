using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Content.ContentWrappers
{
	public abstract class LoadedContent<T> : ILoadedContent<T>, ILoadedContent, IIdentifiedAsset where T : Object
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadingSequence_003Ed__23 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public Task preloadTask;

			public LoadedContent<T> _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

			private TaskAwaiter<object> _003C_003Eu__2;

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
		private struct _003CUnload_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public LoadedContent<T> _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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

		protected const string _errorMsg = "Content wasn't loaded before generating";

		protected readonly AssetReference _reference;

		private bool _isUnloadingRequested;

		private bool _isAfterUnloadAllowed;

		private bool _isLoading;

		private bool _isLoaded;

		private int _counter;

		private Task _innerLoadTask;

		protected readonly bool _debug;

		protected AsyncOperationHandle CurrentHandle
		{
			get
			{
				return default(AsyncOperationHandle);
			}
		}

		public string Id
		{
			get
			{
				return null;
			}
		}

		public string SubAsset
		{
			get
			{
				return null;
			}
		}

		public bool IsLoaded
		{
			get
			{
				return false;
			}
		}

		public float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		public T Value
		{
			get
			{
				return default(T);
			}
		}

		protected LoadedContent(AssetReference reference, LoadFlags loadFlags)
		{
		}

		private LoadedContent()
		{
		}

		public Task Load()
		{
			return null;
		}

		public void LoadSync()
		{
		}

		[AsyncStateMachine(typeof(LoadedContent<>._003CLoadingSequence_003Ed__23))]
		private Task LoadingSequence(Task preloadTask)
		{
			return null;
		}

		[AsyncStateMachine(typeof(LoadedContent<>._003CUnload_003Ed__24))]
		public Task Unload()
		{
			return null;
		}

		protected abstract void AfterLoad();

		protected abstract void AfterUnload();
	}
}
