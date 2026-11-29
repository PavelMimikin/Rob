using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.DefenseBlock;

public class DefenseBlockDatabaseData : CompositeData
{
	public DefenseBlockDefenseModuleSlotsData DefenseModuleSlots { get; }

	public DefenseBlockSpecialModuleSlotsData SpecialModuleSlots { get; }

	public IPrimitiveData<int> DefensePoints { get; }

	public TimestampData RaidLockTs { get; }

	public BoolData IsRaided { get; }

	public StringData RaidId { get; }

	public BoolData NeedSendRaidLockEndAnalytics { get; }
}
