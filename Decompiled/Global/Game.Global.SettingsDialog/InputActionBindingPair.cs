using UI;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog;

public struct InputActionBindingPair(InputAction action, int binderIndex1, int binderIndex2, CompositeButtonView deleteButton)
{
	public readonly InputAction Action = null;

	public readonly int BinderIndex1 = 0;

	public readonly int BinderIndex2 = 0;

	public readonly CompositeButtonView DeleteButton = null;

	public bool AreBindingsEmpty => false;

	public void NullifyBindings()
	{
	}
}
