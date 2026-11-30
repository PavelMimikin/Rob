using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Modules.Analytics;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Backends.Responses.Config;

namespace DevToDev.Core.Internal.Modules.Analytics.Logic
{
	internal interface ILogicAnalyticsModule : IAnalyticsModule, IReleasable
	{
		new bool IsInitialized { get; }

		bool IsSessionActive { get; }

		bool IsTrackingAvailable { get; }

		event Func<Task> OnSessionActivated;

		ExcludeEvents GetExcludeEvents();

		Task PushToken(bool isAllowed, string token);

		Task PushReceived(long pushId);

		Task PushOpened(long pushId, string buttonId);

		void TryGeneratePeopleEvent(bool needFullCard);

		void Cheater(bool cheater);

		void Tester(bool tester);
	}
}
