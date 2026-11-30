using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Builder;
using Models.References.CargoProductionWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	[Serializable]
	public class CargoProductionWorkbenchResultWeightsUpgradeSlotTypeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CargoProductionWorkbenchResultWeightsUpgradeSlotTypeDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		[field: SerializeField]
		public BuilderSlotViewDescription SlotView { get; private set; }
	}
}
