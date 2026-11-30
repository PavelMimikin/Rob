using DevToDev.Core.External.Modules.UserCard;
using DevToDev.Core.Internal.Backends.Responses.Config;

namespace DevToDev.Core.Internal.Modules.UserCard.Logic
{
	internal interface ILogicUserCardModule : IUserCardModule
	{
		bool IsInitialized { get; }

		bool IsTrackingAvailable { get; }

		bool IsSessionActive { get; }

		ExcludeEvents GetExcludeEvents();
	}
}
