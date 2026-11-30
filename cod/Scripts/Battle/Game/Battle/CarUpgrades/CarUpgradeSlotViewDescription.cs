using System;
using Models.References.Car.Upgrades;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.CarUpgrades
{
	[Serializable]
	public class CarUpgradeSlotViewDescription
	{
		[field: SerializeField]
		public CarUpgradeType Type { get; private set; }

		[field: SerializeField]
		public LocalizedString MiniTooltipTitle { get; private set; }
	}
}
