using System;
using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inputs;
using Game.Global.Clan.Model;
using Game.Shared.Models;
using Models.References.ClanBattle;

namespace Game.Global.Clan.ProtectionSchedule
{
	public class ProtectionScheduleTooltipUpdater : IUpdater
	{
		private readonly InputModel _inputModel;

		private readonly ClanModel _clanModel;

		private readonly RealmInfoModel _realmInfoModel;

		private readonly ProtectionContext _protectionContext;

		private readonly INow _now;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly ProtectionScheduleTooltipView _tooltipView;

		private readonly ClanBattleAuctionPeriodConfig _periodConfig;

		private readonly ClanBattlePhaseTimesConfig _phaseTimesConfig;

		private readonly List<IDisposableContent<ProtectionScheduleTimePanelView>> _timePanels;

		private int _startOffsetIndex;

		private long _nextRefreshTs;

		private bool _isOpen;

		public ProtectionScheduleTooltipUpdater(InputModel inputModel, ClanModel clanModel, RealmInfoModel realmInfoModel, ProtectionContext protectionContext, int schedulesCount, INow now, GlobalUISoundModel uiSoundModel, ProtectionScheduleTooltipView tooltipView, IComponentInstantiateContent<ProtectionScheduleTimePanelView> timePanelTemplate, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private int GetStartOffsetIndex()
		{
			return 0;
		}

		private void RefreshTimePanels(long now)
		{
		}

		private static ProtectionScheduleTimePanelView.PhaseState GetPhaseState(long phaseEndTs, long now)
		{
			return ProtectionScheduleTimePanelView.PhaseState.Upcoming;
		}

		private void RefreshOnPhaseEnd(long phaseEndTs, long now)
		{
		}

		private static TimeSpan GetLocalTimeOfDay(long ts)
		{
			return default(TimeSpan);
		}

		private void ClearTimePanels()
		{
		}
	}
}
