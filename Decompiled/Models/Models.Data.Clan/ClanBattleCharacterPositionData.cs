using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Models.LocationBounds;

namespace Models.Data.Clan;

public class ClanBattleCharacterPositionData : CompositeData
{
	public IPrimitiveData<int> X { get; }

	public IPrimitiveData<int> Z { get; }

	public ClanBattleCharacterPositionData(LocationBoundsModel locationBoundsModel)
	{
	}
}
