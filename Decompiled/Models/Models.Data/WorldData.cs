using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Chat;
using Models.References;
using Models.References.Location;

namespace Models.Data;

public class WorldData : CompositeData
{
	public ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> BattleCharacterSlots { get; }

	public ChatMessagesData Chat { get; }

	public IPrimitiveData<long> DisconnectDueToPlayersCountTs { get; }

	public RandomLootObjectItemsData RandomLootObjectItems { get; }

	public WorldData(ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> characterSlots, LocationDescription location, BattleModeDescription battleMode)
	{
	}
}
