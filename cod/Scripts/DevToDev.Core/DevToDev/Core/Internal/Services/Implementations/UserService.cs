using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entities;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal class UserService : IUserService, IReleasable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSetUserLevel_003Ed__49 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public int level;

			public UserService _003C_003E4__this;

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
		private struct _003CActivateUser_003Ed__60 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public string userId;

			public UserService _003C_003E4__this;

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
		private struct _003CRemoveInactiveUsers_003Ed__66 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public UserService _003C_003E4__this;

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

		private IStateManager stateManager;

		private IRepository<ProjectEntry> projectRepository;

		private IRepository<UserEntry> userRepository;

		private IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository;

		private IRepository<CurrencyAccrualInfoEntry> currencyAccrualsInfoRepository;

		private IRepository<CurrencyAccrualEntry> currencyAccrualRepository;

		private IRepository<EventEntry> eventRepository;

		private IRepository<LevelResourceEntry> levelResourceRepository;

		private IRepository<PackageEntry> packageRepository;

		private IRepository<UserParameterEntry> userParameterRepository;

		private IRepository<UserParametersInfoEntry> userParametersInfoRepository;

		private LocationEntity locationEntity;

		public bool IsInitialized { get; private set; }

		public bool AlwaysNeedBackendIdsRequest { get; set; }

		public bool IsUserActive
		{
			get
			{
				return false;
			}
		}

		public bool IsDefaultUser
		{
			get
			{
				return false;
			}
		}

		public bool IsLevelResourcesSuspended
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsBalanceSent
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool HasDevToDevIds
		{
			get
			{
				return false;
			}
		}

		public bool NeedResetDevToDevIds
		{
			get
			{
				return false;
			}
		}

		public string ActiveUserId
		{
			get
			{
				return null;
			}
		}

		public long ActiveUserDevToDevId
		{
			get
			{
				return 0L;
			}
		}

		public event Action OnIdentifiersErased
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

		public event Func<Task> OnLevelChanged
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

		public event Func<UserEntry, Task> OnUserChanged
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

		public event Func<long[], Task> OnUserDeleted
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

		public UserService(IStateManager stateManager, IRepository<ProjectEntry> projectRepository, IRepository<UserEntry> userRepository, IRepository<TutorialStepMarkEntry> tutorialStepMarkRepository, IRepository<CurrencyAccrualInfoEntry> currencyAccrualsInfoRepository, IRepository<CurrencyAccrualEntry> currencyAccrualRepository, IRepository<EventEntry> eventRepository, IRepository<LevelResourceEntry> levelResourceRepository, IRepository<PackageEntry> packageRepository, IRepository<UserParameterEntry> userParameterRepository, IRepository<UserParametersInfoEntry> userParametersInfoRepository)
		{
		}

		public void Initialize()
		{
		}

		public int GetUserLevel()
		{
			return 0;
		}

		[AsyncStateMachine(typeof(_003CSetUserLevel_003Ed__49))]
		public Task SetUserLevel(int level)
		{
			return null;
		}

		public LocationEntity GetLocation()
		{
			return null;
		}

		public void ActivateLocation(string name, int? difficulty, string source)
		{
		}

		public void ClearLocation(bool writeLog)
		{
		}

		public void ResetUserToDefault()
		{
		}

		public void ChangeUserId(string userId, bool dropDefault)
		{
		}

		public void ReplaceUserId(string fromUserId, string toUserId)
		{
		}

		[AsyncStateMachine(typeof(_003CActivateUser_003Ed__60))]
		public Task ActivateUser(string userId)
		{
			return null;
		}

		public void CreateUser(string userId, bool isDefault = true)
		{
		}

		public bool Contains(string userId)
		{
			return false;
		}

		public bool ContainsDefaultUser()
		{
			return false;
		}

		public void RemoveUser(string userId)
		{
		}

		private void RemoveUser(UserEntry userEntry)
		{
		}

		[AsyncStateMachine(typeof(_003CRemoveInactiveUsers_003Ed__66))]
		public Task RemoveInactiveUsers()
		{
			return null;
		}

		public bool IsTutorialStepMarked(long step)
		{
			return false;
		}

		public void MarkTutorialStep(long step)
		{
		}

		public void DropBackendIdsForAllUsers()
		{
		}

		public int GetLevelOfUser(long userId)
		{
			return 0;
		}

		public IDictionary<string, int> GetUsersData()
		{
			return null;
		}

		private T ReceiveActiveUserProperty<T>(Func<UserEntry, T> getter)
		{
			return default(T);
		}

		private void UpdateActiveUser(Action<UserEntry> updater)
		{
		}

		private void EnsureInitialized()
		{
		}

		public void Release()
		{
		}
	}
}
