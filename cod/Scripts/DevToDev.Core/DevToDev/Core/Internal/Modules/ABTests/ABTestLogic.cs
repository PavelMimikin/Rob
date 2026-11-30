using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Modules.ABTests;
using DevToDev.Core.External.Tools.Queue;
using DevToDev.Core.Internal.Backends;
using DevToDev.Core.Internal.Backends.Json;
using DevToDev.Core.Internal.Backends.Json.ABTests;
using DevToDev.Core.Internal.Backends.Json.Identification;
using DevToDev.Core.Internal.Controllers;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Entities.Events;
using DevToDev.Core.Internal.Domain.Models.ABTests;
using DevToDev.Core.Internal.Platforms;
using DevToDev.Core.Internal.Restrictions;
using DevToDev.Core.Internal.Services.ABTests;
using DevToDev.Core.Internal.Services.Base;
using DevToDev.Core.Internal.Services.Implementations;
using DevToDev.Core.Internal.Storages.Entries;
using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.Internal.Modules.ABTests
{
	internal class ABTestLogic : IABTestsModule
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CApplyConfig_003Ed__65 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CInitModule_003Ed__66 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CResetConfig_003Ed__67 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CResetActiveConfigData_003Ed__68 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CInvalidateActiveConfig_003Ed__69 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CConfigActualization_003Ed__70 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CTrySearchLocalExperiment_003Ed__77 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CUpdateAudienceState_003Ed__83 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

			public UserDataJson userData;

			private DeviceInfo _003CdeviceInfo_003E5__2;

			private int _003CuserLevel_003E5__3;

			private PeopleEventEntity _003CpeopleEvent_003E5__4;

			private ConfiguredTaskAwaitable<DisplayInfo>.ConfiguredTaskAwaiter _003C_003Eu__1;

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
		private struct _003CChangeUser_003Ed__85 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

			public UserEntry previousUser;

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
		private struct _003CConfigService_OnConfigUpdate_003Ed__86 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

			public RemoteConfigJson config;

			private TaskAwaiter _003C_003Eu__1;

			private ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter _003C_003Eu__2;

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
		private struct _003CPeopleService_OnUserCardChange_003Ed__93 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CUserService_OnLevelChanged_003Ed__94 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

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
		private struct _003CUserService_OnUserChanged_003Ed__95 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public ABTestLogic _003C_003E4__this;

			public UserEntry previousUser;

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

		private readonly IActivityService activityService;

		private readonly IApplicationService applicationService;

		private readonly IBounder bounder;

		private readonly IConfigService configService;

		private readonly IDeviceService deviceService;

		private readonly IEventsController eventsController;

		private readonly IInvolvedExperimentsService involvedExperimentsService;

		private readonly IPeopleService peopleService;

		private readonly IProjectService projectService;

		private readonly IRemoteConfigService remoteConfigService;

		private readonly IReportService reportService;

		private readonly IStateService stateService;

		private readonly ITaskQueue mainTaskQueue;

		private readonly ISuitableExperimentsService suitableExperimentsService;

		private readonly IABTestsTasksService abTestsTasksService;

		private readonly IUserConfigService userConfigService;

		private readonly IUserService userService;

		private readonly IValidator validator;

		private bool needCache;

		private bool isABLogicStopped;

		private bool isApplicationForeground;

		public bool ToInit { get; set; }

		public Action<ERemoteConfigReceiveResult> OnRemoteConfigReceive { get; set; }

		public Action<ERemoteConfigChangeResult, Error> OnRemoteConfigChange { get; set; }

		public Action OnRemoteConfigPrepare { get; set; }

		public Action<IDictionary<string, ERemoteConfigSource>> OnRemoteConfigUpdate { get; set; }

		public Action OnRemoteConfigDeleteExperiment { get; set; }

		public IDictionary<string, object> RemoteParams
		{
			get
			{
				return null;
			}
		}

		public bool IsTestExperimentActive
		{
			get
			{
				return false;
			}
		}

		public IDictionary<string, object> DefaultParams
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public double GroupDefinitionWaiting
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public double RemoteConfigWaiting
		{
			get
			{
				return 0.0;
			}
			set
			{
			}
		}

		public bool IsCacheTestExperimentRequested
		{
			get
			{
				return false;
			}
		}

		public ABTestLogic(IEventsController eventsController, IApplicationService applicationService, IConfigService configService, IRemoteConfigService remoteConfigService, IInvolvedExperimentsService involvedExperimentsService, ISuitableExperimentsService suitableExperimentsService, IUserConfigService userConfigService, IABTestsTasksService abTestsTasksService, IActivityService activityService, IUserService userService, IProjectService projectService, IReportService reportService, IDeviceService deviceService, IPeopleService peopleService, IStateService stateService, ITaskQueue mainTaskQueue, IValidator validator, IBounder bounder)
		{
		}

		public IDictionary<string, RemoteConfigValue> GetConfig()
		{
			return null;
		}

		public IDictionary<string, RemoteConfigValue> GetTestExperimentConfig()
		{
			return null;
		}

		public IDictionary<string, RemoteConfigValue> GetConfigWithoutTestingExperiment()
		{
			return null;
		}

		public IDictionary<string, ERemoteConfigSource> GetChangedConfigParams()
		{
			return null;
		}

		public void SetCurrentUserLevel(int? level)
		{
		}

		public void ClearUpdatedKeys()
		{
		}

		[AsyncStateMachine(typeof(_003CApplyConfig_003Ed__65))]
		public Task ApplyConfig()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CInitModule_003Ed__66))]
		public Task InitModule()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CResetConfig_003Ed__67))]
		public Task ResetConfig()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CResetActiveConfigData_003Ed__68))]
		public Task ResetActiveConfigData()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CInvalidateActiveConfig_003Ed__69))]
		public Task InvalidateActiveConfig()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConfigActualization_003Ed__70))]
		private Task ConfigActualization()
		{
			return null;
		}

		private bool UpdateConfig(ABTestsExperimentMarkerEntity marker = null)
		{
			return false;
		}

		private bool IsTestingExperiment()
		{
			return false;
		}

		private void RestartSearchExperiment(bool toDefaults = false)
		{
		}

		private void SearchSuitableExperiment(EventEntry eventEntry)
		{
		}

		private void ProcessFoundExperiments(long[] suitableExperimentIds)
		{
		}

		private bool TryUpdateParametersOnActiveExperiment()
		{
			return false;
		}

		[AsyncStateMachine(typeof(_003CTrySearchLocalExperiment_003Ed__77))]
		private Task<bool> TrySearchLocalExperiment()
		{
			return null;
		}

		private void StartReportSending()
		{
		}

		private void StartSearchExperiment()
		{
		}

		private void StopAndRestart(long[] experimentIds, bool toDefaults = false)
		{
		}

		private void TryActivateExperiment(ABTestsExperimentMarkerEntity experimentMarker)
		{
		}

		private void TryIntersectionParameters(ABTestsExperimentMarkerEntity experimentMarker)
		{
		}

		[AsyncStateMachine(typeof(_003CUpdateAudienceState_003Ed__83))]
		private Task UpdateAudienceState(UserDataJson userData)
		{
			return null;
		}

		private void ConfigReceivedNotification(bool isEmpty)
		{
		}

		[AsyncStateMachine(typeof(_003CChangeUser_003Ed__85))]
		private Task ChangeUser(UserEntry previousUser)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CConfigService_OnConfigUpdate_003Ed__86))]
		private Task ConfigService_OnConfigUpdate(RemoteConfigJson config)
		{
			return null;
		}

		private IDictionary<string, ERemoteConfigSource> ConvertDiffToUpdatedKeys(RemoteConfigDiff diff)
		{
			return null;
		}

		private IDictionary<string, ERemoteConfigSource> UpdateKeysWithActiveExperiment(string[] experimentKeys, RemoteConfigDiff remoteConfigDiff, bool experimentIsExpired)
		{
			return null;
		}

		private void SaveUpdatedExperimentKeys(ABTestsExperimentMarkerEntity experimentMarker)
		{
		}

		private Task ConfigService_OnOfferNoConnection()
		{
			return null;
		}

		private Task ConfigService_OnOfferUpdate(ABTestsInvolvedExperimentsJson involvedExperiments, ABTestsSuitableExperiment[] sutableExperiments)
		{
			return null;
		}

		private Task ConfigService_OnOfferUserChanged(Error error)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CPeopleService_OnUserCardChange_003Ed__93))]
		private Task PeopleService_OnUserCardChange()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUserService_OnLevelChanged_003Ed__94))]
		private Task UserService_OnLevelChanged()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUserService_OnUserChanged_003Ed__95))]
		private Task UserService_OnUserChanged(UserEntry previousUser)
		{
			return null;
		}

		private Task UserService_OnUserDeleted(long[] userIds)
		{
			return null;
		}

		private Task ApplicationService_OnApplicationActivate()
		{
			return null;
		}

		private Task ApplicationService_OnApplicationDeactivate()
		{
			return null;
		}

		public void CacheTestExperiment()
		{
		}
	}
}
