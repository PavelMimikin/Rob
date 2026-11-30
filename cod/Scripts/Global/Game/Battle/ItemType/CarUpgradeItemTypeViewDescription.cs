using System.Collections.Generic;
using Game.Global.Inventory;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[CreateAssetMenu(fileName = "CarUpgradeItemTypeViewDescription", menuName = "ScriptableObjects/ViewDescription/ItemType/CarUpgradeItemTypeViewDescription")]
	public class CarUpgradeItemTypeViewDescription : InventoryItemTypeViewDescription
	{
		public override InventoryItemType Type
		{
			get
			{
				return InventoryItemType.Ammo;
			}
		}

		[field: SerializeField]
		public List<LocalizedString> RarityDescriptions { get; set; }

		[field: SerializeField]
		public List<LocalizedString> StatsStrength { get; set; }

		[field: SerializeField]
		public List<LocalizedString> StatNames { get; set; }
	}
}
