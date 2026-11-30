using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmSelectionCellView : MonoBehaviour
	{
		[field: SerializeField]
		public MeshFilter MeshFilter { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRenderer { get; private set; }

		public void SetPosition(Vector3 localPosition)
		{
		}

		public void UpdateCell(float outlineWidth, Color outlineColor)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
