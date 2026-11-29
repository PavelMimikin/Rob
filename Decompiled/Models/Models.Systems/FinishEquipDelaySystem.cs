using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.EquipSlotsDelays;
using Models.Models.ItemInHands;
using Models.Models.LastQuickSlot;
using Models.Models.TakeInHandsIntentionOnEquipDelayEnds;
using Models.Models.WorldEntities;
using Models.References.Inventory;

namespace Models.Systems;

public class FinishEquipDelaySystem : System<(int id, TakeInHandsIntentionOnEquipDelayEndsModel equipIntentionAfterEquipDelayModel, EquipSlotsDelaysModel equipSlotsDelaysModel, ItemInHandsModel itemInHandsModel, LastQuickSlotModel lastQuickSlotModel)>
{
	private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _characters;

	public FinishEquipDelaySystem(WorldEntitiesModel worldEntitiesModel)
		: base(0)
	{
	}

	protected override void Tick(ITick tick)
	{
	}

	private static bool TryGetEquipSlotWithFinishedDelay(EquipSlotsDelaysModel equipSlotsDelaysModel, long now, long nextTickTs, out EquipSlotDescription resultEquipSlotDescription)
	{
		resultEquipSlotDescription = null;
		return false;
	}
}
