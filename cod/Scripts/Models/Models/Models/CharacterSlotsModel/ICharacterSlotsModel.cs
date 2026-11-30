using Models.Models.BattleCharacterSlots;

namespace Models.Models.CharacterSlotsModel
{
	public interface ICharacterSlotsModel
	{
		int Count { get; }

		bool TryGetSlotByEntityId(int entityId, out BattleCharacterSlotModel model);

		bool TryGetSlotByPublicId(long publicId, out BattleCharacterSlotModel model);

		bool TryGetPublicIdByEntityId(int entityId, out long publicId);

		bool TryGetEntityIdByPublicId(long publicId, out int entityId);
	}
}
