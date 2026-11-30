using System;
using Core.Updater;
using Framework.Core.Now;
using Game.Global.Clan.Model;
using Game.Global.ModalDialog;
using Models.References.ClanBattle;
using UI;

namespace Game.Global.Clan.ClanDialog.ProtectionContainer
{
	public class ClanModalChooseTimeSliderUpdater : IUpdater
	{
		private readonly SliderTimeModel _sliderTimeModel;

		private readonly Text<TimeSpan> _currentTime;

		private readonly ClanBattleAuctionPeriodConfig _clanBattleAuctionPeriodConfig;

		private readonly ModalDialogModel _modalDialogModel;

		private readonly INow _now;

		private readonly ClanModel _clanModel;

		private int _value;

		public ClanModalChooseTimeSliderUpdater(SliderTimeModel sliderTimeModel, GlobalModel globalModel, Text<TimeSpan> currentTime, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig)
		{
		}

		public void Update()
		{
		}
	}
}
