using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Content.ContentWrappers
{
	public class SceneContent<T> : ILoadedContent, ISceneContent where T : Component
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoad_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SceneContent<T> _003C_003E4__this;

			private TaskAwaiter<SceneInstance> _003C_003Eu__1;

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
		private struct _003CUnload_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SceneContent<T> _003C_003E4__this;

			private TaskAwaiter<SceneInstance> _003C_003Eu__1;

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

		private readonly AssetReference _reference;

		private readonly bool _needActivate;

		private T _component;

		private AsyncOperationHandle<SceneInstance> _handle;

		public float PercentComplete
		{
			get
			{
				return 0f;
			}
		}

		public string Id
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

		public T Value
		{
			get
			{
				return default(T);
			}
		}

		public Scene Scene { get; private set; }

		public SceneContent(AssetReference reference, bool needActivate)
		{
		}

		[AsyncStateMachine(typeof(SceneContent<>._003CLoad_003Ed__5))]
		public Task Load()
		{
			return null;
		}

		[AsyncStateMachine(typeof(SceneContent<>._003CUnload_003Ed__6))]
		public Task Unload()
		{
			return null;
		}
	}
}
