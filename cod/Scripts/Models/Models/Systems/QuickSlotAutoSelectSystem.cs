using System;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacter;
using Models.Models.CharacterInterrupt;
using Models.Models.EquipSlotsDelays;
using Models.Models.EventModel;
using Models.Models.ItemActionProcess;
using Models.Models.LastQuickSlot;
using Models.Models.PrimitiveModel;
using Models.Models.QuickSlots;
using Models.Models.Request;
using Models.Models.SelectedQuickSlot;
using Models.Models.TakeInHandsIntentionOnEquipDelayEnds;
using Models.Models.WorldEntities;
using Models.Models.WorldInterruptModel;
using Models.References.Battle;
using Models.References.Inventory;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "selectedSlotModel", "slots", "selectSlotRequest", "itemActionProcess", "lastQuickSlotModel", "role", "selectNotEmptyQuickSlotEvent", "characterInterruptModel", "equipSlotsDelays",
		"takeInHandsIntentionOnEquipDelayEnds", null, null, null, null
	})]
	public class QuickSlotAutoSelectSystem : System<ValueTuple<int, SelectedQuickSlotModel, QuickSlotsModel, RequestModel<QuickSlotDescription>, ItemActionProcessModel, LastQuickSlotModel, IPrimitiveModel<PlayerRoleDescription>, ValueTuple<IEventModel, CharacterInterruptModel, EquipSlotsDelaysModel, TakeInHandsIntentionOnEquipDelayEndsModel>>>
	{
		private readonly IWorldInterruptModel _worldInterruptModel;

		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacters;

		public QuickSlotAutoSelectSystem(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private bool TryGetQuickSlotToSet(long now, QuickSlotDescription currentSlot, LastQuickSlotModel lastQuickSlotModel, QuickSlotsModel slots, EquipSlotsDelaysModel equipSlotsDelays, SelectedQuickSlotModel selectedSlotModel, out QuickSlotDescription newSlot, out bool setTakeInHandsIntentionOnEquipDelayEnds)
		{
			newSlot = null;
			setTakeInHandsIntentionOnEquipDelayEnds = default(bool);
			return false;
		}

		private bool TryGetAvailableQuickSlotToSelect(long now, QuickSlotsModel slots, EquipSlotsDelaysModel equipSlotsDelays, out QuickSlotDescription slot)
		{
			slot = null;
			return false;
		}

		private bool IsQuickSlotAvailableToSelect(long now, QuickSlotDescription quickSlotDescription, QuickSlotsModel slotsModel, EquipSlotsDelaysModel equipSlotsDelays)
		{
			return false;
		}

		private static bool IsQuickSlotHasItem(QuickSlotDescription quickSlotDescription, QuickSlotsModel slotsModel)
		{
			return false;
		}
	}
}
