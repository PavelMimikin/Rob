using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Backends.Json;
using DevToDev.Core.Internal.Backends.Json.ABTests;
using DevToDev.Core.Internal.Backends.Json.Identification;
using DevToDev.Core.Internal.Backends.Responses;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Restrictions;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;
using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.Internal.Services.Implementations;

internal sealed class ConfigsService : IConfigService, IReleasable
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyBackendIdentifiers_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public ConfigsService _003C_003E4__this;

		public UserDataJson userData;

		public Identifiers identifiers;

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

	private const int SDK_CONFIG_RECEIVING_REPEAT_PROGRESSION_DELAY = 60000;

	private IStateManager stateManager;

	private IABTestsManager abTestsManager;

	private IRepository<ProjectEntry> projectRepository;

	private IRepository<UserEntry> userRepository;

	private IBackend backend;

	private ITaskQueue mainTaskQueue;

	private ITaskQueue networkTaskQueue;

	private IValidator validator;

	private bool released;

	private bool sdkConfigReceiving;

	private string userIdsReceivingOperationGuid;

	private bool abRemoteConfigRequestInProcess;

	[CompilerGenerated]
	private Func<Task> m_OnSdkConfigUpdate;

	[CompilerGenerated]
	private Func<Task> m_OnUserCountingTypeChange;

	[CompilerGenerated]
	private Func<Task> m_OnIdentifiersUpdate;

	[CompilerGenerated]
	private Func<RemoteConfigJson, Task> m_OnConfigUpdate;

	[CompilerGenerated]
	private Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> m_OnOfferUpdate;

	[CompilerGenerated]
	private Func<Task> m_OnOfferNoConnection;

	[CompilerGenerated]
	private Func<Error, Task> m_OnOfferUserChanged;

	public event Func<Task> OnSdkConfigUpdate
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

	public event Func<Task> OnUserCountingTypeChange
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

	public event Func<Task> OnIdentifiersUpdate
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

	public event Func<RemoteConfigJson, Task> OnConfigUpdate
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

	public event Func<ABTestsInvolvedExperimentsJson, ABTestsSuitableExperiment[], Task> OnOfferUpdate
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

	public event Func<Task> OnOfferNoConnection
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

	public event Func<Error, Task> OnOfferUserChanged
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

	public ConfigsService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ProjectEntry> projectRepository, IRepository<UserEntry> userRepository, IBackend backend, ITaskQueue mainTaskQueue, ITaskQueue networkTaskQueue, IValidator validator)
	{
	}

	public void Release()
	{
	}

	public void ReceivingSdkConfig()
	{
	}

	private void ReceivingSdkConfig(int previousRepeatDelay)
	{
	}

	public void ReceivingUserBackendIds()
	{
	}

	private void TryRequestUserBackendIds(string applicationId, long userId, Identifiers identifiers, int attempt, string guid)
	{
	}

	private void UpdateIdentifiersManually(long userId, string guid, ErrorResponse response)
	{
	}

	private void UpdateIdentifiers(long userId, string guid, SuccessResponse<UserDataJson> userDataResponse)
	{
	}

	[AsyncStateMachine(typeof(_003CApplyBackendIdentifiers_003Ed__42))]
	private Task ApplyBackendIdentifiers(Identifiers identifiers, UserDataJson userData)
	{
		return null;
	}

	public void ReceiveABConfig()
	{
	}

	public void ReceiveABBackendOffers()
	{
	}

	private void RunWithDelay(int milliseconds, Action action)
	{
	}

	private void RunInMainTaskQueueWithDelay(int milliseconds, Action action)
	{
	}

	private void RunInMainTaskQueueWithDelay(int milliseconds, Func<Task> action)
	{
	}

	private bool ValidateTrackingForABTests()
	{
		return false;
	}
}
