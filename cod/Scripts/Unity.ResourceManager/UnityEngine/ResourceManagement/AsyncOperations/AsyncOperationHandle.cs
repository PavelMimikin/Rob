using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace UnityEngine.ResourceManagement.AsyncOperations
{
	public struct AsyncOperationHandle<TObject> : IEnumerator, IEquatable<AsyncOperationHandle<TObject>>
	{
		internal AsyncOperationBase<TObject> m_InternalOp;

		private int m_Version;

		private string m_LocationName;

		internal int Version
		{
			get
			{
				return 0;
			}
		}

		internal string LocationName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string DebugName
		{
			get
			{
				return null;
			}
		}

		internal AsyncOperationBase<TObject> InternalOp
		{
			get
			{
				return null;
			}
		}

		public bool IsDone
		{
			get
			{
				return false;
			}
		}

		public Exception OperationException
		{
			get
			{
				return null;
			}
		}

		public float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		internal int ReferenceCount
		{
			get
			{
				return 0;
			}
		}

		public TObject Result
		{
			get
			{
				return default(TObject);
			}
		}

		public AsyncOperationStatus Status
		{
			get
			{
				return AsyncOperationStatus.None;
			}
		}

		public Task<TObject> Task
		{
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		public event Action<AsyncOperationHandle<TObject>> Completed
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<AsyncOperationHandle> CompletedTypeless
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<AsyncOperationHandle> Destroyed
		{
			add
			{
			}
			remove
			{
			}
		}

		public static implicit operator AsyncOperationHandle(AsyncOperationHandle<TObject> obj)
		{
			return default(AsyncOperationHandle);
		}

		internal AsyncOperationHandle(AsyncOperationBase<TObject> op)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		public DownloadStatus GetDownloadStatus()
		{
			return default(DownloadStatus);
		}

		internal DownloadStatus InternalGetDownloadStatus(HashSet<object> visited)
		{
			return default(DownloadStatus);
		}

		internal AsyncOperationHandle(IAsyncOperation op)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle(IAsyncOperation op, int version)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle(IAsyncOperation op, string locationName)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle(IAsyncOperation op, int version, string locationName)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle<TObject> Acquire()
		{
			return default(AsyncOperationHandle<TObject>);
		}

		public void ReleaseHandleOnCompletion()
		{
		}

		public void GetDependencies(List<AsyncOperationHandle> deps)
		{
		}

		public bool Equals(AsyncOperationHandle<TObject> other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public TObject WaitForCompletion()
		{
			return default(TObject);
		}

		public bool IsValid()
		{
			return false;
		}

		public void Release()
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}
	}
	public struct AsyncOperationHandle : IEnumerator
	{
		internal IAsyncOperation m_InternalOp;

		private int m_Version;

		private string m_LocationName;

		internal int Version
		{
			get
			{
				return 0;
			}
		}

		internal string LocationName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string DebugName
		{
			get
			{
				return null;
			}
		}

		private IAsyncOperation InternalOp
		{
			get
			{
				return null;
			}
		}

		public bool IsDone
		{
			get
			{
				return false;
			}
		}

		public Exception OperationException
		{
			get
			{
				return null;
			}
		}

		public float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		internal int ReferenceCount
		{
			get
			{
				return 0;
			}
		}

		public object Result
		{
			get
			{
				return null;
			}
		}

		public AsyncOperationStatus Status
		{
			get
			{
				return AsyncOperationStatus.None;
			}
		}

		public Task<object> Task
		{
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		public event Action<AsyncOperationHandle> Completed
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<AsyncOperationHandle> Destroyed
		{
			add
			{
			}
			remove
			{
			}
		}

		internal AsyncOperationHandle(IAsyncOperation op)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle(IAsyncOperation op, int version)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle(IAsyncOperation op, string locationName)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle(IAsyncOperation op, int version, string locationName)
		{
			m_InternalOp = null;
			m_Version = 0;
			m_LocationName = null;
		}

		internal AsyncOperationHandle Acquire()
		{
			return default(AsyncOperationHandle);
		}

		public void ReleaseHandleOnCompletion()
		{
		}

		public AsyncOperationHandle<T> Convert<T>()
		{
			return default(AsyncOperationHandle<T>);
		}

		public bool Equals(AsyncOperationHandle other)
		{
			return false;
		}

		public void GetDependencies(List<AsyncOperationHandle> deps)
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public bool IsValid()
		{
			return false;
		}

		public DownloadStatus GetDownloadStatus()
		{
			return default(DownloadStatus);
		}

		internal DownloadStatus InternalGetDownloadStatus(HashSet<object> visited)
		{
			return default(DownloadStatus);
		}

		public void Release()
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public object WaitForCompletion()
		{
			return null;
		}
	}
}
