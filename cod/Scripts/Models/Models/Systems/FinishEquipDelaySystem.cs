using System;
using System.Runtime.CompilerServices;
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

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "equipIntentionAfterEquipDelayModel", "equipSlotsDelaysModel", "itemInHandsModel", "lastQuickSlotModel" })]
	public class FinishEquipDelaySystem : System<ValueTuple<int, TakeInHandsIntentionOnEquipDelayEndsModel, EquipSlotsDelaysModel, ItemInHandsModel, LastQuickSlotModel>>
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
}
