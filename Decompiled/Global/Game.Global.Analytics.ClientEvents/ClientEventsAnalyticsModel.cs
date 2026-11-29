using System.Collections.Generic;
using Analytics.ClientEvents;
using Game.Global.ImprisonmentYears;
using Game.Shared.Models;
using Models.Models.ExpiringResource;
using Models.Models.RegionUserBattleRoom;

namespace Game.Global.Analytics.ClientEvents;

public class ClientEventsAnalyticsModel
{
	private readonly IImprisonmentYearsReadonlyModel _imprisonmentYears;

	private readonly LoadingModel _loadingModel;

	private readonly RegionUserBattleRoomModel _battleRoomModel;

	private Dictionary<(ClientEventTag, ClientEventLabel), ExpiringResourceModel> _antiSpam;

	public int ImprisonmentYears => 0;

	public Dictionary<(ClientEventTag, ClientEventLabel), ExpiringResourceModel> AntiSpam => null;

	public string Location => null;

	public ClientEventsAnalyticsModel(IImprisonmentYearsReadonlyModel imprisonmentYears, LoadingModel loadingModel, RegionUserBattleRoomModel battleRoomModel)
	{
	}
}
