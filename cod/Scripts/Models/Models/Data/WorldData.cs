using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data.Chat;
using Models.References;
using Models.References.Location;

namespace Models.Data
{
	public class WorldData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> _003CBattleCharacterSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatMessagesData _003CChat_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CDisconnectDueToPlayersCountTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RandomLootObjectItemsData _003CRandomLootObjectItems_003Ek__BackingField;

		public ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> BattleCharacterSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CBattleCharacterSlots_003Ek__BackingField;
			}
		}

		public ChatMessagesData Chat
		{
			[CompilerGenerated]
			get
			{
				return _003CChat_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> DisconnectDueToPlayersCountTs
		{
			[CompilerGenerated]
			get
			{
				return _003CDisconnectDueToPlayersCountTs_003Ek__BackingField;
			}
		}

		public RandomLootObjectItemsData RandomLootObjectItems
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjectItems_003Ek__BackingField;
			}
		}

		public WorldData(ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> characterSlots, LocationDescription location, BattleModeDescription battleMode)
		{
		}
	}
}
