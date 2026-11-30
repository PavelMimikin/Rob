using System.Runtime.CompilerServices;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog
{
	[IsReadOnly]
	public struct InputActionBinderData
	{
		public readonly ControlActionBinderButton view;

		public readonly short category;

		public readonly InputAction action;

		public readonly int binderIndex;

		public readonly bool isHold;

		public readonly bool isMouseScrollBind;

		public InputActionBinderData(ControlActionBinderButton view, short category, InputAction action, int binderIndex, bool isHold = false, bool isMouseScrollBind = true)
		{
			this.view = null;
			this.category = 0;
			this.action = null;
			this.binderIndex = 0;
			this.isHold = false;
			this.isMouseScrollBind = false;
		}
	}
}
