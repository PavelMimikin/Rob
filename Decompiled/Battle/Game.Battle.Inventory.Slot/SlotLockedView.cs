using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Inventory.Slot;

public class SlotLockedView : MonoBehaviour
{
	public enum LockType
	{
		None,
		Default,
		VendorTree
	}

	[SerializeField]
	private GameObject _blackout;

	[field: SerializeField]
	public EnumStateElement<LockType> LockTypeState { get; private set; }

	public void SetLocked(bool hasBlackout, LockType lockType)
	{
	}
}
