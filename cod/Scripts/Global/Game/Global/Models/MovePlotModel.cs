using Models.Data;
using Models.References;

namespace Game.Global.Models
{
	public class MovePlotModel
	{
		private readonly RegionUserClientData _regionUserData;

		public long RaidLockEndTs;

		public SettlementDescription MovePlotTargetSettlement
		{
			get
			{
				return null;
			}
		}

		public int MovePlotTargetSpotIndex
		{
			get
			{
				return 0;
			}
		}

		public MovePlotModel(RegionUserClientData regionUserData)
		{
		}
	}
}
