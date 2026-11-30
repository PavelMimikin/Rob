using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Builder;
using Models.References.CargoOpenWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.CargoOpenWorkbench
{
	[Serializable]
	public class CargoWorkbenchTypeViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CargoWorkbenchTypeDescription> Identified { get; private set; }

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
