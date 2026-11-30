using UnityEngine;

namespace Game.Realm.Sectors
{
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	public class RealmBurnCellsView : MonoBehaviour
	{
		[field: SerializeField]
		public MeshFilter MeshFilter { get; private set; }

		[field: SerializeField]
		public MeshRenderer MeshRenderer { get; private set; }

		public void UpdateOutline(float outlineWidth, Color outlineColor)
		{
		}

		public void UpdateCells(float edgeWidth, Color edgeColor, Color cellsColor)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
