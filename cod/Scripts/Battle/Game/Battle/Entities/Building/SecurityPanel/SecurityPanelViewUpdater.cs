using Content;
using Core;
using Core.Updater;
using Game.Global.SoundEmit;
using Game.Locations;
using Game.Shared.Models;
using Game.Targets;
using Models.Models.SecurityPanel;

namespace Game.Battle.Entities.Building.SecurityPanel
{
	public class SecurityPanelViewUpdater : IStoppedUpdater
	{
		private readonly IStoppedUpdater _updater;

		public SecurityPanelViewUpdater(SecurityPanelModel panelModel, BattleModel battleModel, IRegisterDisposable registerDisposable, BattleScreenContent screenContent, PersonalNotificationModel personalNotificationModel, ITargetSubsystem targetSubsystem, GlobalUISoundModel uiSoundModel, LocationScreenViewModel locationScreenViewModel, IComponentInstantiateContent<SoundEmitterView> soundEmitterView)
		{
		}

		public void Update()
		{
		}

		public void Stop()
		{
		}
	}
}
