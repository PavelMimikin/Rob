using Models.Data;
using Models.References;

namespace Models.Models.BattleCharacterSlots;

public class BattleCharacterSlotModel
{
	private const int _defaultEntityId = -1;

	private readonly BattleCharacterSlotData _data;

	public BattleCharacterSlotDescription Description { get; }

	public bool IsEmpty => false;

	public int EntityId => 0;

	public long PublicId => 0L;

	public string Nickname => null;

	public string ClanTag => null;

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

	public bool HasChatAccess => false;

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
