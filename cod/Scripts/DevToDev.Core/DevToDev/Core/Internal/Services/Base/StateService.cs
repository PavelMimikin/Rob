using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Base
{
	internal class StateService : IStateService, IReleasable
	{
		public bool IsAnalyticsInitialized { get; set; }

		public void Release()
		{
		}
	}
}
