using Game.Battle.Entities.Plot;
using Game.Battle.EntityModel.Cargo;
using Game.Battle.Target;
using Game.Locations;
using Models.References.CargoProductionWorkbench;
using UnityEngine;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchView : MonoBehaviour, IRoomCulledView
	{
		[field: SerializeField]
		public Collider TargetCollider { get; set; }

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public UpgradeSlotContent<CargoProductionWorkbenchResultWeightsUpgradeSlotDescription>[] SlotsUpgradeContents { get; set; }

		[field: SerializeField]
		public Transform TimerParent { get; set; }

		[field: SerializeField]
		public Transform MarkerRoot { get; set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; set; }

		[field: SerializeField]
		public CargoSlotView[] CargoSlotViews { get; set; }

		public void SetRoomCulled(bool value)
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
