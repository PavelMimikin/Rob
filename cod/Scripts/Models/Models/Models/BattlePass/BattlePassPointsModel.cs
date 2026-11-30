using Framework.Replication.Data.Primitive;
using Models.Data.BattlePass;
using Models.References.BattlePass;

namespace Models.Models.BattlePass
{
	public class BattlePassPointsModel
	{
		private readonly IPrimitiveData<int> _points;

		private readonly IPrimitiveData<BattlePassDescription> _battlePass;

		public BattlePassPointsModel(BattlePassPointsData data)
		{
		}

		public int GetPoints(long now)
		{
			return 0;
		}

		public void Set(int points, long now)
		{
		}

		public void Inc(int points, long now)
		{
		}

		public void Dec(int points, long now)
		{
		}

		public void Clear()
		{
		}

		private void SetPoints(int points)
		{
		}
	}
}
