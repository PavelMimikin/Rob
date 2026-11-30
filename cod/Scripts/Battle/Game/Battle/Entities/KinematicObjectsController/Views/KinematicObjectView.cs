using UnityEngine;

namespace Game.Battle.Entities.KinematicObjectsController.Views
{
	public class KinematicObjectView : MonoBehaviour
	{
		[field: SerializeField]
		public AkRoomPortal RoomPortal { get; set; }
	}
}
