using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal sealed class ActivityService : IActivityService, IReleasable
	{
		private IStateManager stateManager;

		private IRepository<UserEntry> userRepository;

		public bool IsActive { get; private set; }

		public long SessionId
		{
			get
			{
				return 0L;
			}
		}

		public ActivityService(IStateManager stateManager, IRepository<UserEntry> userRepository)
		{
		}

		public void Release()
		{
		}

		public bool StartActivity()
		{
			return false;
		}

		public long StopActivity()
		{
			return 0L;
		}

		public void UpdateLastForegroundCheckTime()
		{
		}

		public long GetSessionIdOfUser(long userId)
		{
			return 0L;
		}
	}
}
