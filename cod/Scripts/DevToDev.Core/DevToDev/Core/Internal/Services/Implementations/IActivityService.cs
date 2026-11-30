using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IActivityService : IReleasable
	{
		bool IsActive { get; }

		long SessionId { get; }

		bool StartActivity();

		long StopActivity();

		void UpdateLastForegroundCheckTime();

		long GetSessionIdOfUser(long userId);
	}
}
