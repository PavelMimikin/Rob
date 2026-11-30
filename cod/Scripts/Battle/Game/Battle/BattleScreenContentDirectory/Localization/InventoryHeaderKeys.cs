using System;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.BattleScreenContentDirectory.Localization
{
	[Serializable]
	public class InventoryHeaderKeys
	{
		[field: Header("---Inventories---")]
		[field: SerializeField]
		public LocalizedString InventoryHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString EquipmentHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString TemporaryStorageHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString CopSalaryBoxHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString CarBenchHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString HelicopterBenchHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString MoneyWorkbenchHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString CollectionTableHeader { get; private set; }

		[field: SerializeField]
		public LocalizedString ShelvingHeader { get; private set; }
	}
}
