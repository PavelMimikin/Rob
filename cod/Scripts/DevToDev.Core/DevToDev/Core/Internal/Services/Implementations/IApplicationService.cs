using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IApplicationService : IReleasable
	{
		string ApplicationVersion { get; set; }

		event Func<Task> OnApplicationActivate;

		event Func<Task> OnApplicationDeactivate;

		void Initialize();

		bool ValidateReadinessForInitialization();
	}
}
