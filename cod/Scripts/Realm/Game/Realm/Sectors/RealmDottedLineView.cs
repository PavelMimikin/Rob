using UnityEngine;

namespace Game.Realm.Sectors
{
	public class RealmDottedLineView : MonoBehaviour
	{
		private Material _unselectedMaterial;

		private Material _selectedMaterial;

		private bool? _isSelected;

		[field: SerializeField]
		public int Sector1 { get; private set; }

		[field: SerializeField]
		public int Sector2 { get; private set; }

		[field: SerializeField]
		public MeshRenderer DotsRenderer { get; private set; }

		[field: SerializeField]
		public MeshRenderer SpacesRenderer { get; private set; }

		[field: SerializeField]
		public Material UnselectedMaterial { get; private set; }

		[field: SerializeField]
		public Material SelectedMaterial { get; private set; }

		public void UpdateSector(float outlineWidth, Color outlineColor, bool selected)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
