using System;
using Core;
using Framework.Core.Identified;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Inventory
{
	[Serializable]
	public class EquipmentSlotViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<EquipSlotDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString MiniTooltipTitle { get; private set; }

		[field: SerializeField]
		public LocalizedString MiniTooltipDescription { get; private set; }
	}
}
