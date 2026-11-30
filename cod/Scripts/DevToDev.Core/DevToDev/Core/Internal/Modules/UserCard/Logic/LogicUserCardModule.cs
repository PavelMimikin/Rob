using System.Threading.Tasks;
using DevToDev.Core.External.Modules.UserCard;
using DevToDev.Core.Internal.Backends.Responses.Config;
using DevToDev.Core.Internal.Modules.Analytics.Logic;
using DevToDev.Core.Internal.Services.Implementations;

namespace DevToDev.Core.Internal.Modules.UserCard.Logic
{
	internal class LogicUserCardModule : ILogicUserCardModule, IUserCardModule
	{
		private readonly ILogicAnalyticsModule analyticsLogic;

		private readonly IPeopleService peopleService;

		private readonly IProjectService projectService;

		public bool IsInitialized
		{
			get
			{
				return false;
			}
		}

		public bool IsTrackingAvailable
		{
			get
			{
				return false;
			}
		}

		public bool IsSessionActive
		{
			get
			{
				return false;
			}
		}

		public LogicUserCardModule(ILogicAnalyticsModule analyticsLogic, IPeopleService peopleService, IProjectService projectService)
		{
		}

		public ExcludeEvents GetExcludeEvents()
		{
			return null;
		}

		public Task<object> Get(string key)
		{
			return null;
		}

		public Task Set(string key, bool value)
		{
			return null;
		}

		public Task Set(string key, long value)
		{
			return null;
		}

		private void SendOvercountParams()
		{
		}

		public Task Set(string key, double value)
		{
			return null;
		}

		public Task Set(string key, string value)
		{
			return null;
		}

		public Task Unset(params string[] keys)
		{
			return null;
		}

		public Task Increment(string key, long value)
		{
			return null;
		}

		public Task Increment(string key, double value)
		{
			return null;
		}

		public Task ClearUser()
		{
			return null;
		}

		private void AssertThatLogicIsInitialized()
		{
		}
	}
}
