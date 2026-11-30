using System.Collections.Generic;
using Framework.Core.Collections;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.References;

namespace Models.Models.BattleCharacterSlots
{
	public class BattleCharacterSlotsModel
	{
		private readonly Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> _slots;

		public ReadOnly.Dictionary<BattleCharacterSlotDescription, BattleCharacterSlotModel> Slots { get; private set; }

		public BattleCharacterSlotsModel(ReferenceMapData<BattleCharacterSlotDescription, BattleCharacterSlotData> charactersData)
		{
		}
	}
}
