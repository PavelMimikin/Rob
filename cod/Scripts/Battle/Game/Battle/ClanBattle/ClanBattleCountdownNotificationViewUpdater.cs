using AK.Wwise;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Sounds;
using Models.Models.ClanBattle;
using UI;
using UnityEngine;

namespace Game.Battle.ClanBattle
{
	public class ClanBattleCountdownNotificationViewUpdater : IUpdater
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly CountdownNotificationView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly INow _now;

		private readonly GameObject _soundEmitter;

		private readonly RTPC _clanBattleStartCooldownTime;

		private readonly float _secondsToShowCountdown;

		private float _seconds;

		public ClanBattleCountdownNotificationViewUpdater(ClanBattleModel clanBattleModel, CountdownNotificationView view, IRegisterDisposable registerDisposable, INow now, IBattleEntitiesModel battleEntitiesModel, GameObject soundEmitter, BattleUISoundsViewDescription soundsDescription, float secondsToShowCountdown)
		{
		}

		public void Update()
		{
		}
	}
}
