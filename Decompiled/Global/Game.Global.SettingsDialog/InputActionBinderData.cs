using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog;

public readonly struct InputActionBinderData(ControlActionBinderButton view, short category, InputAction action, int binderIndex, bool isHold = false, bool isMouseScrollBind = true)
{
	public readonly ControlActionBinderButton view = null;

	public readonly short category = 0;

	public readonly InputAction action = null;

	public readonly int binderIndex = 0;

	public readonly bool isHold = false;

	public readonly bool isMouseScrollBind = false;
}
