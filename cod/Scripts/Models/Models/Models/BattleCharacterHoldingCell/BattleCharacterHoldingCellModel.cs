using Framework.Replication.Data.Primitive;

namespace Models.Models.BattleCharacterHoldingCell
{
	public class BattleCharacterHoldingCellModel
	{
		private readonly IPrimitiveData<long> _holdingCellReleaseTs;

		public long HoldingCellReleaseTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public BattleCharacterHoldingCellModel(IPrimitiveData<long> holdingCellReleaseTs)
		{
		}
	}
}
