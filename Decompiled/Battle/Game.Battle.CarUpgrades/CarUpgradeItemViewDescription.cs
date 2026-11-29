using System;
using Core;
using Framework.Core.Identified;
using Game.Global.UI.Tooltip;
using UnityEngine;

namespace Game.Battle.CarUpgrades;

[Serializable]
public class CarUpgradeItemViewDescription<T> : IIdentified where T : IIdentified
{
	[field: SerializeField]
	public IdentifiedProperty<T> Identified { get; private set; }

	public string Id => null;

	[field: SerializeField]
	public CarUpgradeViewRarity Rarity { get; private set; }

	[field: SerializeField]
	public CarUpgradeViewProperty UpgradeStat { get; private set; }
}
