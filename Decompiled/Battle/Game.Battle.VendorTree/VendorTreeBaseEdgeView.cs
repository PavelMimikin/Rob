using UnityEngine;
using Utils.UiState;

namespace Game.Battle.VendorTree;

public abstract class VendorTreeBaseEdgeView : MonoBehaviour
{
	public enum Unlock
	{
		Locked,
		Unlocked
	}

	private RectTransform _rectTransform;

	[field: SerializeField]
	public EnumStateElement<Unlock> UnlockState { get; private set; }

	public RectTransform RectTransform => null;
}
