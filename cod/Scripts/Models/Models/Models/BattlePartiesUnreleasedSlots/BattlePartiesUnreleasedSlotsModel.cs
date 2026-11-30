using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References;

namespace Models.Models.BattlePartiesUnreleasedSlots
{
	public class BattlePartiesUnreleasedSlotsModel
	{
		[CompilerGenerated]
		private readonly HashSet<string> _003CPartiesMarkedForCheck_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<string, List<BattleCharacterSlotDescription>> _003CUnreleasedSlotsByParty_003Ek__BackingField;

		public HashSet<string> PartiesMarkedForCheck
		{
			[CompilerGenerated]
			get
			{
				return _003CPartiesMarkedForCheck_003Ek__BackingField;
			}
		}

		public Dictionary<string, List<BattleCharacterSlotDescription>> UnreleasedSlotsByParty
		{
			[CompilerGenerated]
			get
			{
				return _003CUnreleasedSlotsByParty_003Ek__BackingField;
			}
		}

		public void AddUnreleasedSlot(string partyId, BattleCharacterSlotDescription slot)
		{
		}
	}
}
