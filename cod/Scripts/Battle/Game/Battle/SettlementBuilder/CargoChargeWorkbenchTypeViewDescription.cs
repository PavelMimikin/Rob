using System;
using Core;
using Framework.Core.Identified;
using Game.Battle.Builder;
using Models.References.CargoChargeWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder
{
	[Serializable]
	public class CargoChargeWorkbenchTypeViewDescription : IIdentified
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<CargoChargeWorkbenchTypeDescription> Identified { get; private set; }

		[field: SerializeField]
		public BuilderSlotViewDescription SlotView { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
