using System.Collections.Generic;
using Models.Models.BattleCharacterSlots;
using Models.Utils.Collections;

namespace Game.Battle
{
	public class OverlayModel
	{
		private readonly Dictionary<BattleCharacterSlotModel, CharacterOverlayModel> _overlayDict;

		public readonly ReadOnlyDictionaryNonAlloc<BattleCharacterSlotModel, CharacterOverlayModel> OverlayDict;

		public void Add(BattleCharacterSlotModel slot, CharacterOverlayModel model)
		{
		}

		public void Remove(BattleCharacterSlotModel slot)
		{
		}

		public bool TryGetValue(BattleCharacterSlotModel slot, out CharacterOverlayModel model)
		{
			model = null;
			return false;
		}

		public void Clear()
		{
		}
	}
}
