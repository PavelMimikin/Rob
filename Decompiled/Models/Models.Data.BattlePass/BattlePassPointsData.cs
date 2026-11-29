using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.BattlePass;

namespace Models.Data.BattlePass;

public class BattlePassPointsData : CompositeData
{
	public IPrimitiveData<int> Points { get; }

	public IPrimitiveData<BattlePassDescription> BattlePass { get; }
}
