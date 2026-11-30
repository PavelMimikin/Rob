using System;
using AK.Wwise;
using Core;
using Framework.Core.Identified;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.Inventory
{
	[Serializable]
	public class EquipmentSlotSoundsViewDescription : IIdentified
	{
		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public IdentifiedProperty<EquipSlotDelayDescription> Identified { get; private set; }

		[field: SerializeField]
		public Event Equip { get; private set; }

		[field: SerializeField]
		public Event Unequip { get; private set; }
	}
}
