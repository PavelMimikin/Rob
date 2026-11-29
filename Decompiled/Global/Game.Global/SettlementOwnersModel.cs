using System.Collections.Generic;
using Game.Global.Models;
using Models.References;
using Models.References.Realm;

namespace Game.Global;

public class SettlementOwnersModel
{
	private readonly RegionUserModel _regionUserModel;

	public Dictionary<int, global::Models.Data.OwnedSettlementData>.ValueCollection PlayerOwnedSettlements => null;

	public int PlayerOwnedSettlementsAmount => 0;

	public bool CanBuySettlement => false;

	public SettlementOwnersModel(RegionUserModel regionUserModel)
	{
	}

	public bool ContainsPlayerOwnedSettlements((SectorDescription sector, SettlementDescription settlement) item)
	{
		return false;
	}
}
