using Models.Data;
using Models.References;

namespace Game.Global.Models;

public class MovePlotModel
{
	private readonly RegionUserClientData _regionUserData;

	public long RaidLockEndTs;

	public SettlementDescription MovePlotTargetSettlement => null;

	public int MovePlotTargetSpotIndex => 0;

	public MovePlotModel(RegionUserClientData regionUserData)
	{
	}
}
