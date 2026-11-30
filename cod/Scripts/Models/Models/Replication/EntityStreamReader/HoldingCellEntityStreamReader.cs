using Framework.Replication.Enum;
using Models.References.HoldingCell;

namespace Models.Replication.EntityStreamReader
{
	public class HoldingCellEntityStreamReader : LocationEntityStreamReader<HoldingCellEntityDescription>
	{
		public HoldingCellEntityStreamReader(ReadOnlyEnum<HoldingCellEntityDescription> @enum)
			: base((ReadOnlyEnum<HoldingCellEntityDescription>)null)
		{
		}

		protected override int GetEntityId(HoldingCellEntityDescription description)
		{
			return 0;
		}
	}
}
