using System.Runtime.CompilerServices;
using Models.Data;
using Models.References;

namespace Models.Models.BattleCharacterSlots
{
	public class BattleCharacterSlotModel
	{
		private const int _defaultEntityId = -1;

		private readonly BattleCharacterSlotData _data;

		[CompilerGenerated]
		private readonly BattleCharacterSlotDescription _003CDescription_003Ek__BackingField;

		public BattleCharacterSlotDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return false;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public long PublicId
		{
			get
			{
				return 0L;
			}
		}

		public string Nickname
		{
			get
			{
				return null;
			}
		}

		public string ClanTag
		{
			get
			{
				return null;
			}
		}

		public string EOSProductUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool HasChatAccess
		{
			get
			{
				return false;
			}
		}

		public BattleCharacterSlotModel(BattleCharacterSlotData data, BattleCharacterSlotDescription description)
		{
		}

		public void Set(int entityId, long publicId)
		{
		}

		public void SetNickname(string nickname)
		{
		}

		public void SetClanTag(string tag)
		{
		}

		public void SetHasChatAccess(bool hasChatAccess)
		{
		}

		public void Unset()
		{
		}
	}
}
