using System.Collections.Generic;
using Models.References;

namespace Models.Models.BattlePartiesUnreleasedSlots;

public class BattlePartiesUnreleasedSlotsModel
{
	public HashSet<string> PartiesMarkedForCheck { get; }

	public Dictionary<string, List<BattleCharacterSlotDescription>> UnreleasedSlotsByParty { get; }

	public void AddUnreleasedSlot(string partyId, BattleCharacterSlotDescription slot)
	{
	}
}
