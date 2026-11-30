using System;
using DevToDev.Core.External.Tools.Inject;

namespace DevToDev.Core.External.Dependencies.Providers
{
	internal interface ILifecycleProvider : IReleasable
	{
		event Action OnApplicationStart;

		event Action OnApplicationEnterForeground;

		event Action OnApplicationEnterBackground;

		event Action OnApplicationStop;

		bool ValidateReadinessForInitialization();

		void Initialize();
	}
}
