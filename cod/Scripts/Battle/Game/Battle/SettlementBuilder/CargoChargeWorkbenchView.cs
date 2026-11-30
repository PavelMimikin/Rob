using System.Collections.Generic;
using Game.Battle.Entities.Plot;
using Game.Battle.Target;
using Game.Locations;
using Models.References.CargoChargeWorkbench;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchView : MonoBehaviour, IRoomCulledView
	{
		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; private set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; private set; }

		[field: SerializeField]
		public Transform[] Slots { get; private set; }

		[field: SerializeField]
		public List<UpgradeSlotContent<CargoChargeWorkbenchSpeedupUpgradeSlotDescription>> SlotsUpgradeContents { get; private set; }

		[field: SerializeField]
		public TweenGroup DoorAnimation { get; private set; }

		[field: SerializeField]
		public StateGroup WorkingState { get; private set; }

		public void SetRoomCulled(bool value)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
