using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Platforms;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal sealed class ApplicationService : IApplicationService, IReleasable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003C_003CApplicationActivateEventHandler_003Eb__19_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ApplicationService _003C_003E4__this;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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
		private struct _003C_003CApplicationDeactivateEventHandler_003Eb__20_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ApplicationService _003C_003E4__this;

			private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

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

		private readonly IStateManager stateManager;

		private readonly IPlatform platform;

		private readonly IRepository<ProjectEntry> projectRepository;

		private readonly ITaskQueue mainTaskQueue;

		private bool initialized;

		public string ApplicationVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event Func<Task> OnApplicationActivate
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

		public event Func<Task> OnApplicationDeactivate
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

		public ApplicationService(IStateManager stateManager, IPlatform platform, IRepository<ProjectEntry> projectRepository, ITaskQueue mainTaskQueue)
		{
		}

		public void Release()
		{
		}

		public void Initialize()
		{
		}

		public bool ValidateReadinessForInitialization()
		{
			return false;
		}

		private void EnsureInitialized()
		{
		}

		private void ApplicationActivateEventHandler()
		{
		}

		private void ApplicationDeactivateEventHandler()
		{
		}
	}
}
