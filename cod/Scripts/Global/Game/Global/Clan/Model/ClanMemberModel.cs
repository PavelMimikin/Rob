using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Clan;
using Models.References;
using Models.References.Clan;
using Models.References.Location;
using Models.References.Realm;

namespace Game.Global.Clan.Model
{
	public class ClanMemberModel
	{
		private readonly ClanMemberData _data;

		private readonly IPrimitiveData<ClanMemberSlotDescription> _dataLeaderSlot;

		[CompilerGenerated]
		private readonly ClanMemberSlotDescription _003CSlot_003Ek__BackingField;

		public ClanMemberSlotDescription Slot
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot_003Ek__BackingField;
			}
		}

		public bool IsExist
		{
			get
			{
				return false;
			}
		}

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public string Name
		{
			get
			{
				return null;
			}
		}

		public ClanRankDescription Rank
		{
			get
			{
				return null;
			}
		}

		public bool IsLeader
		{
			get
			{
				return false;
			}
		}

		public bool IsOnline
		{
			get
			{
				return false;
			}
		}

		public long LastOnlineTs
		{
			get
			{
				return 0L;
			}
		}

		public LocationDescription Location
		{
			get
			{
				return null;
			}
		}

		public SettlementDescription Settlement
		{
			get
			{
				return null;
			}
		}

		public SectorDescription Sector
		{
			get
			{
				return null;
			}
		}

		public bool IsClanBattle
		{
			get
			{
				return false;
			}
		}

		public ClanMemberModel(ClanMemberSlotDescription slot, ClanMemberData data, IPrimitiveData<ClanMemberSlotDescription> dataLeaderSlot)
		{
		}
	}
}
