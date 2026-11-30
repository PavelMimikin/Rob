using UnityEngine;

namespace Game.Battle.Inventory.Progress
{
	public class InventoryProgressView : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _transformProgress;

		[SerializeField]
		private RectTransform _transform;

		private float _progress;

		private Vector2 _size;

		public void SetSize(Vector2 value)
		{
		}

		public void SetPosition(Vector2 position)
		{
		}

		public void SetProgress(float progress)
		{
		}
	}
}
