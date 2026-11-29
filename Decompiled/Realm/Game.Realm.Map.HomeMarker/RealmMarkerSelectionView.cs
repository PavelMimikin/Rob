using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Map.HomeMarker;

public class RealmMarkerSelectionView : MonoBehaviour
{
	public enum IconState
	{
		None,
		Hover,
		Selected
	}

	[SerializeField]
	private EnumStateElement<IconState> _selectionState;

	private bool _isSelected;

	public void SetSelectionState(IconState state)
	{
	}
}
