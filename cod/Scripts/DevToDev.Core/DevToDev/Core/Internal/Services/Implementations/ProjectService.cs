using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Restrictions;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal class ProjectService : IProjectService, IReleasable
	{
		private IStateManager stateManager;

		private IRepository<ProjectEntry> projectRepository;

		private IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository;

		private IValidator validator;

		private IDeviceService deviceService;

		public bool IsUserCounting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsRefererSent
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public long CountForRequest
		{
			get
			{
				return 0L;
			}
		}

		public long ServerTime
		{
			get
			{
				return 0L;
			}
		}

		public long SavedTime
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public bool TrackingAvailable
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public ProjectService(IStateManager stateManager, IRepository<ProjectEntry> projectRepository, IRepository<RealCurrencyPaymentMarkEntry> realCurrencyPaymentMarkRepository, IValidator validator, IDeviceService deviceService)
		{
		}

		public void Initialize(string appKey)
		{
		}

		private void MigrateExcludes(ProjectEntry project, SdkVersions versions)
		{
		}

		public ExcludeEvents GetExcludeEvents()
		{
			return null;
		}

		public bool IsRealCurrencyPaymentMarked(string orderId)
		{
			return false;
		}

		public void MarkRealCurrencyPayment(string orderId)
		{
		}

		public long GetNumberOfCurrencies()
		{
			return 0L;
		}

		public long GetUserCardKeyCount()
		{
			return 0L;
		}

		public void UpdateValidator()
		{
		}

		public string GetApplicationVersion()
		{
			return null;
		}

		private ProjectEntry InstantiateDefaultProject(string applicationKey)
		{
			return null;
		}

		public void Release()
		{
		}
	}
}
