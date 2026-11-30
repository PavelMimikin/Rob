using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Base
{
	internal interface IStateService : IReleasable
	{
		bool IsAnalyticsInitialized { get; set; }
	}
}
