using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Battle.Inventory
{
	public class DropAreaView : MonoBehaviour, IDropHandler, IEventSystemHandler
	{
		public bool IsDropped { get; private set; }

		public Vector3 StartPosition { get; private set; }

		public Vector2 Position { get; private set; }

		public int PointerId { get; private set; }

		public void OnDrop(PointerEventData eventData)
		{
		}

		public void ResetDrop()
		{
		}
	}
}
