using System;
using Core;
using Framework.Core.Identified;
using Game.Global.UI.Tooltip;

namespace Game.Battle.CarUpgrades
{
	[Serializable]
	public class CarUpgradeItemViewDescription<T> : IIdentified where T : IIdentified
	{
		public IdentifiedProperty<T> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public CarUpgradeViewRarity Rarity { get; private set; }

		public CarUpgradeViewProperty UpgradeStat { get; private set; }
	}
}
