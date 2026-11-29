using System.Collections.Generic;
using Models.Models.BattleCharacterSlots;
using Models.Models.CharacterSlotsModel;
using Models.References;

namespace ClientCore.CharacterSlotsModel;

public class ClientCharacterSlotsModel : ICharacterSlotsModel
{
	private readonly Dictionary<long, BattleCharacterSlotModel> _slotByPublicId;

	private readonly Dictionary<int, BattleCharacterSlotModel> _slotByEntityId;

	private readonly Dictionary<BattleCharacterSlotModel, (int EntityId, long PublicId)> _idsBySlots;

	private readonly Dictionary<BattleCharacterSlotDescription, (int EntityId, long PublicId)> _idsBySlotDescription;

	public int Count { get; private set; }

	public BattleCharacterSlotModel this[int id] => null;

	public void Remove(BattleCharacterSlotModel slotModel)
	{
	}

	public void Add(BattleCharacterSlotModel slotModel)
	{
	}

	public bool ContainsSlot(BattleCharacterSlotModel slot)
	{
		return false;
	}

	public bool TryGetIdsBySlot(BattleCharacterSlotModel slot, out (int EntityId, long PublicId) ids)
	{
		ids = default;
		return false;
	}

	public bool TryIdsBySlotDescription(BattleCharacterSlotDescription slot, out (int EntityId, long PublicId) ids)
	{
		ids = default;
		return false;
	}

	public bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model)
	{
		model = null;
		return false;
	}

	public bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model)
	{
		model = null;
		return false;
	}

	public bool TryGetPublicIdByEntityId(int entityId, out long publicId)
	{
		publicId = default;
		return false;
	}

	public bool TryGetEntityIdByPublicId(long publicId, out int entityId)
	{
		entityId = default;
		return false;
	}
}
