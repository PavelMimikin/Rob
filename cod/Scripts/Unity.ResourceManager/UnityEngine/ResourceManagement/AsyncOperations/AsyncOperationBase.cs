using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace UnityEngine.ResourceManagement.AsyncOperations
{
	public abstract class AsyncOperationBase<TObject> : IAsyncOperation
	{
		private int m_referenceCount;

		internal AsyncOperationStatus m_Status;

		internal Exception m_Error;

		internal ResourceManager m_RM;

		internal int m_Version;

		private DelegateList<AsyncOperationHandle> m_DestroyedAction;

		private DelegateList<AsyncOperationHandle<TObject>> m_CompletedActionT;

		private Action<IAsyncOperation> m_OnDestroyAction;

		private Action<AsyncOperationHandle> m_dependencyCompleteAction;

		protected internal bool HasExecuted;

		private TaskCompletionSource<TObject> m_taskCompletionSource;

		private TaskCompletionSource<object> m_taskCompletionSourceTypeless;

		private bool m_InDeferredCallbackQueue;

		private DelegateList<float> m_UpdateCallbacks;

		private Action<float> m_UpdateCallback;

		protected virtual float Progress
		{
			get
			{
				return 0f;
			}
		}

		protected virtual string DebugName
		{
			get
			{
				return null;
			}
		}

		public TObject Result { get; set; }

		internal int Version
		{
			get
			{
				return 0;
			}
		}

		internal bool CompletedEventHasListeners
		{
			get
			{
				return false;
			}
		}

		internal bool DestroyedEventHasListeners
		{
			get
			{
				return false;
			}
		}

		internal Action<IAsyncOperation> OnDestroy
		{
			set
			{
			}
		}

		protected internal int ReferenceCount
		{
			get
			{
				return 0;
			}
		}

		public bool IsRunning { get; internal set; }

		internal Task<TObject> Task
		{
			get
			{
				return null;
			}
		}

		Task<object> IAsyncOperation.Task
		{
			get
			{
				return null;
			}
		}

		internal AsyncOperationStatus Status
		{
			get
			{
				return AsyncOperationStatus.None;
			}
		}

		internal Exception OperationException
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		internal object Current
		{
			get
			{
				return null;
			}
		}

		internal bool IsDone
		{
			get
			{
				return false;
			}
		}

		internal float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		internal AsyncOperationHandle<TObject> Handle
		{
			get
			{
				return default(AsyncOperationHandle<TObject>);
			}
		}

		int IAsyncOperation.Version
		{
			get
			{
				return 0;
			}
		}

		int IAsyncOperation.ReferenceCount
		{
			get
			{
				return 0;
			}
		}

		float IAsyncOperation.PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		AsyncOperationStatus IAsyncOperation.Status
		{
			get
			{
				return AsyncOperationStatus.None;
			}
		}

		Exception IAsyncOperation.OperationException
		{
			get
			{
				return null;
			}
		}

		bool IAsyncOperation.IsDone
		{
			get
			{
				return false;
			}
		}

		AsyncOperationHandle IAsyncOperation.Handle
		{
			get
			{
				return default(AsyncOperationHandle);
			}
		}

		Action<IAsyncOperation> IAsyncOperation.OnDestroy
		{
			set
			{
			}
		}

		string IAsyncOperation.DebugName
		{
			get
			{
				return null;
			}
		}

		Type IAsyncOperation.ResultType
		{
			get
			{
				return null;
			}
		}

		internal event Action Executed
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

		internal event Action<AsyncOperationHandle<TObject>> Completed
		{
			add
			{
			}
			remove
			{
			}
		}

		internal event Action<AsyncOperationHandle> Destroyed
		{
			add
			{
			}
			remove
			{
			}
		}

		internal event Action<AsyncOperationHandle> CompletedTypeless
		{
			add
			{
			}
			remove
			{
			}
		}

		event Action<AsyncOperationHandle> IAsyncOperation.CompletedTypeless
		{
			add
			{
			}
			remove
			{
			}
		}

		event Action<AsyncOperationHandle> IAsyncOperation.Destroyed
		{
			add
			{
			}
			remove
			{
			}
		}

		protected abstract void Execute();

		protected virtual void Destroy()
		{
		}

		public virtual void GetDependencies(List<AsyncOperationHandle> dependencies)
		{
		}

		internal static string ShortenPath(string p, bool keepExtension)
		{
			return null;
		}

		public void WaitForCompletion()
		{
		}

		protected virtual bool InvokeWaitForCompletion()
		{
			return false;
		}

		protected internal void IncrementReferenceCount()
		{
		}

		protected internal void DecrementReferenceCount()
		{
		}

		public override string ToString()
		{
			return null;
		}

		private void RegisterForDeferredCallbackEvent(bool incrementReferenceCount = true)
		{
		}

		internal bool MoveNext()
		{
			return false;
		}

		internal void Reset()
		{
		}

		internal void InvokeCompletionEvent()
		{
		}

		private void UpdateCallback(float unscaledDeltaTime)
		{
		}

		public void Complete(TObject result, bool success, string errorMsg)
		{
		}

		public void Complete(TObject result, bool success, string errorMsg, bool releaseDependenciesOnFailure)
		{
		}

		public void Complete(TObject result, bool success, Exception exception, bool releaseDependenciesOnFailure = true)
		{
		}

		internal void Start(ResourceManager rm, AsyncOperationHandle dependency, DelegateList<float> updateCallbacks)
		{
		}

		internal void InvokeExecute()
		{
		}

		object IAsyncOperation.GetResultAsObject()
		{
			return null;
		}

		void IAsyncOperation.GetDependencies(List<AsyncOperationHandle> deps)
		{
		}

		void IAsyncOperation.DecrementReferenceCount()
		{
		}

		void IAsyncOperation.IncrementReferenceCount()
		{
		}

		void IAsyncOperation.InvokeCompletionEvent()
		{
		}

		void IAsyncOperation.Start(ResourceManager rm, AsyncOperationHandle dependency, DelegateList<float> updateCallbacks)
		{
		}

		internal virtual void ReleaseDependencies()
		{
		}

		DownloadStatus IAsyncOperation.GetDownloadStatus(HashSet<object> visited)
		{
			return default(DownloadStatus);
		}

		internal virtual DownloadStatus GetDownloadStatus(HashSet<object> visited)
		{
			return default(DownloadStatus);
		}
	}
}
