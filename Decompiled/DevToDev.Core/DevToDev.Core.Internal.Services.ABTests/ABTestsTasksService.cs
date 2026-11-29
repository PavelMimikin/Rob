using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.Internal.Services.ABTests;

internal class ABTestsTasksService : IABTestsTasksService
{
	public ICustomTimerTask ConfigTask { get; }

	public ICustomTimerTask ActivationTask { get; }
}
