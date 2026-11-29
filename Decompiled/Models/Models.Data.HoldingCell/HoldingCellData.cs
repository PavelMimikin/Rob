using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.HoldingCell;

namespace Models.Data.HoldingCell;

public class HoldingCellData : CompositeData
{
	public HoldingCellDescription Description { get; }

	public IPrimitiveData<long> LastReleaseTs { get; }

	public HoldingCellData(HoldingCellDescription description)
	{
	}
}
