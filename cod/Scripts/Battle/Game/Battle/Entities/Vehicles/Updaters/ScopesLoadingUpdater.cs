using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Content.ContentWrappers;
using Core.Updater;
using Game.Global;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class ScopesLoadingUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadContent_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ILoadedContentScope viewDescription;

			public ScopesLoadingUpdater _003C_003E4__this;

			private ILoadedContent[] _003CcontentToLoad_003E5__2;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnloadContent_003Ed__5 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ILoadedContentScope viewDescription;

			public bool isLastConsumer;

			public ScopesLoadingUpdater _003C_003E4__this;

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

		private readonly ScopesLoadingModel _model;

		private readonly Dictionary<ILoadedContentScope, int> _scopeRefCounts;

		private int _countLoading;

		public ScopesLoadingUpdater(ScopesLoadingModel model)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CUnloadContent_003Ed__5))]
		private void UnloadContent(ILoadedContentScope viewDescription, bool isLastConsumer)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadContent_003Ed__6))]
		private void LoadContent(ILoadedContentScope viewDescription)
		{
		}
	}
}
