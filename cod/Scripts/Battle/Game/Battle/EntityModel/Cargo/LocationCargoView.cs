using System;
using UnityEngine;

namespace Game.Battle.EntityModel.Cargo
{
	[Serializable]
	public class LocationCargoView
	{
		[SerializeField]
		public int EntityId;

		[field: SerializeField]
		public CargoSlotView Slot { get; private set; }

		[field: SerializeField]
		public CargoView Cargo { get; private set; }

		public LocationCargoView(int entityId, CargoSlotView slot, CargoView cargo)
		{
		}
	}
}
