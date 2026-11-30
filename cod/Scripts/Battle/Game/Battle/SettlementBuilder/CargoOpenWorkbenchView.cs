using System.Collections.Generic;
using Game.Battle.Entities.Plot;
using Game.Battle.Target;
using Game.Locations;
using Models.References.CargoOpenWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchView : MonoBehaviour, IRoomCulledView
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public List<UpgradeSlotContent<CargoOpenWorkbenchAdditionalSlotUpgradeSlotDescription>> AdditionalSlotsUpgradeContents { get; private set; }

		[field: SerializeField]
		public List<UpgradeSlotContent<CargoOpenWorkbenchSpeedupUpgradeSlotDescription>> SpeedupUpgradeContents { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Transform[] Slots { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
