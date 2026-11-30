using Core;
using Core.Updater;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.References.HideObject;

namespace Game.Battle.HideObject
{
	public class HideObjectUpdater : IUpdater
	{
		private readonly IUpdater _playerHideObjectAnimationUpdater;

		public HideObjectUpdater(ITargetSubsystem targetSubsystem, HideObjectView hideObjectView, PersonalNotificationModel personalNotificationModel, LocationHideObjectDescription hideObjectDescription, IRegisterDisposable registerDisposable, BattleModel battleModel, GlobalUISoundModel uiSoundModel, BattleScreenContent battleScreenContent)
		{
		}

		public void Update()
		{
		}
	}
}
