using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.UI.Tooltip;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.CarUpgrades
{
	public class CarUpgradeItemsViewDescription : ScriptableObject
	{
		[SerializeField]
		private EcuCarUpgradeViewDescription _ecuCarUpgradeViewDescription;

		[SerializeField]
		private EngineCoolingCarUpgradeViewDescription _engineCoolingCarUpgradeViewDescription;

		[SerializeField]
		private PoliceRadioCarUpgradeViewDescription _policeRadioCarUpgradeViewDescription;

		[SerializeField]
		private SteeringRackCarUpgradeViewDescription _steeringRackCarUpgradeViewDescription;

		[SerializeField]
		private SuspensionCarUpgradeViewDescription _suspensionCarUpgradeViewDescription;

		[SerializeField]
		private TurbochargerCarUpgradeViewDescription _turbochargerCarUpgradeViewDescription;

		[TupleElementNames(new string[] { "rarity", "upgradeStat" })]
		private Dictionary<InventoryItemDescription, ValueTuple<CarUpgradeViewRarity, CarUpgradeViewProperty>> _dictionary;

		public bool TryGetValue(InventoryItemDescription description, out CarUpgradeViewRarity rarity, out CarUpgradeViewProperty upgradeStat)
		{
			rarity = default(CarUpgradeViewRarity);
			upgradeStat = default(CarUpgradeViewProperty);
			return false;
		}

		private void TryInit()
		{
		}
	}
}
