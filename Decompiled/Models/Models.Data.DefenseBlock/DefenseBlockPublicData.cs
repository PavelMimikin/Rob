using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.DefenseBlock;

public class DefenseBlockPublicData : CompositeData
{
	public TimestampData RaidLockTs { get; }

	public BoolData IsRaided { get; }

	public BoolData IsSlotsEmpty { get; }

	public DefenseBlockPublicData()
	{
	}

	public DefenseBlockPublicData(TimestampData raidLockTs, BoolData isRaided)
	{
	}
}
