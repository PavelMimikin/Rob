using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Builder;
using Models.References.CargoChargeWorkbench;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.ItemType
{
	[Serializable]
	public class CargoChargeWorkbenchSpeedupUpgradeSlotTypeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CargoChargeWorkbenchSpeedupUpgradeSlotTypeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public LocalizedString Label { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription SlotView { get; private set; }
	}
}
