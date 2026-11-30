using UI;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog
{
	public struct InputActionBindingPair
	{
		public readonly InputAction Action;

		public readonly int BinderIndex1;

		public readonly int BinderIndex2;

		public readonly CompositeButtonView DeleteButton;

		public bool AreBindingsEmpty
		{
			get
			{
				return false;
			}
		}

		public InputActionBindingPair(InputAction action, int binderIndex1, int binderIndex2, CompositeButtonView deleteButton)
		{
			Action = null;
			BinderIndex1 = 0;
			BinderIndex2 = 0;
			DeleteButton = null;
		}

		public void NullifyBindings()
		{
		}
	}
}
