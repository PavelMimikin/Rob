using System;
using Core;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[Serializable]
	public class WorkbenchUpgrade
	{
		[SerializeField]
		public IdentifiedProperty<InventoryItemDescription> Id;

		[SerializeField]
		public LocalizedString TooltipDescription;
	}
}
