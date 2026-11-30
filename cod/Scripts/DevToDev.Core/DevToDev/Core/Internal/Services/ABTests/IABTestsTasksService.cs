using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal interface IABTestsTasksService
	{
		ICustomTimerTask ConfigTask { get; }

		ICustomTimerTask ActivationTask { get; }
	}
}
