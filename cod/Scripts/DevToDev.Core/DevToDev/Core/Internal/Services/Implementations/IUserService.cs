using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entities;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IUserService : IReleasable
	{
		bool IsInitialized { get; }

		bool IsUserActive { get; }

		bool IsDefaultUser { get; }

		bool IsLevelResourcesSuspended { get; set; }

		bool IsBalanceSent { get; set; }

		bool HasDevToDevIds { get; }

		bool NeedResetDevToDevIds { get; }

		string ActiveUserId { get; }

		long ActiveUserDevToDevId { get; }

		bool AlwaysNeedBackendIdsRequest { get; set; }

		event Action OnIdentifiersErased;

		event Func<Task> OnLevelChanged;

		event Func<UserEntry, Task> OnUserChanged;

		event Func<long[], Task> OnUserDeleted;

		void Initialize();

		int GetUserLevel();

		Task SetUserLevel(int level);

		LocationEntity GetLocation();

		void ActivateLocation(string name, int? difficulty, string source);

		void ClearLocation(bool writeLog);

		void ResetUserToDefault();

		void ChangeUserId(string userId, bool dropDefault);

		void ReplaceUserId(string fromUserId, string toUserId);

		Task ActivateUser(string userId);

		void CreateUser(string userId, bool isDefault);

		bool Contains(string userId);

		void RemoveUser(string userId);

		Task RemoveInactiveUsers();

		bool IsTutorialStepMarked(long step);

		void MarkTutorialStep(long step);

		void DropBackendIdsForAllUsers();

		int GetLevelOfUser(long userId);

		IDictionary<string, int> GetUsersData();
	}
}
