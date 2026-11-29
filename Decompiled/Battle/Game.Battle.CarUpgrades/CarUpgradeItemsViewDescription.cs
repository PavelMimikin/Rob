using System.Collections.Generic;
using Game.Global.UI.Tooltip;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Battle.CarUpgrades;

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

	private Dictionary<InventoryItemDescription, (CarUpgradeViewRarity rarity, CarUpgradeViewProperty upgradeStat)> _dictionary;

	public bool TryGetValue(InventoryItemDescription description, out CarUpgradeViewRarity rarity, out CarUpgradeViewProperty upgradeStat)
	{
		rarity = default;
		upgradeStat = default;
		return false;
	}

	private void TryInit()
	{
	}
}
