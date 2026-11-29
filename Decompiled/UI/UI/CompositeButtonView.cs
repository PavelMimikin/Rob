using UnityEngine;

namespace UI;

[RequireComponent(typeof(ClickButtonView))]
[RequireComponent(typeof(PointerButtonView))]
public class CompositeButtonView : MonoBehaviour
{
	[field: SerializeField]
	public ClickButtonView ClickButtonView { get; private set; }

	[field: SerializeField]
	public PointerButtonView PointerButtonView { get; private set; }

	public bool IsClicked => false;

	public bool IsInteractable => false;

	public void SetInteractable(bool isActive, bool instantly = false)
	{
	}
}
