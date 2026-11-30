using System;
using System.Collections.Generic;
using Analytics.ClientEvents;
using Game.Global.ImprisonmentYears;
using Game.Shared.Models;
using Models.Models.ExpiringResource;
using Models.Models.RegionUserBattleRoom;

namespace Game.Global.Analytics.ClientEvents
{
	public class ClientEventsAnalyticsModel
	{
		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

		private readonly LoadingModel _loadingModel;

		private readonly RegionUserBattleRoomModel _battleRoomModel;

		private Dictionary<ValueTuple<ClientEventTag, ClientEventLabel>, ExpiringResourceModel> _antiSpam;

		public int ImprisonmentYears
		{
			get
			{
				return 0;
			}
		}

		public Dictionary<ValueTuple<ClientEventTag, ClientEventLabel>, ExpiringResourceModel> AntiSpam
		{
			get
			{
				return null;
			}
		}

		public string Location
		{
			get
			{
				return null;
			}
		}

		public ClientEventsAnalyticsModel(IImprisonmentYearsReadonlyModel imprisonmentYears, LoadingModel loadingModel, RegionUserBattleRoomModel battleRoomModel)
		{
		}
	}
}
