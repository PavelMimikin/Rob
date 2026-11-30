using System.Runtime.CompilerServices;
using DevToDev.Core.Internal.Tools;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal class ABTestsTasksService : IABTestsTasksService
	{
		[CompilerGenerated]
		private readonly ICustomTimerTask _003CConfigTask_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICustomTimerTask _003CActivationTask_003Ek__BackingField;

		public ICustomTimerTask ConfigTask
		{
			[CompilerGenerated]
			get
			{
				return _003CConfigTask_003Ek__BackingField;
			}
		}

		public ICustomTimerTask ActivationTask
		{
			[CompilerGenerated]
			get
			{
				return _003CActivationTask_003Ek__BackingField;
			}
		}
	}
}
