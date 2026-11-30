using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class BattleEntityIdData : IntData
	{
		public const int Empty = -1;

		public BattleEntityIdData()
			: base(0, 0)
		{
		}
	}
}
