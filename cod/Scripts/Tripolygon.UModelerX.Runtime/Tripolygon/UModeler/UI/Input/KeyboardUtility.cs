using UnityEngine;

namespace Tripolygon.UModeler.UI.Input
{
	public static class KeyboardUtility
	{
		public static bool IsCapsLock;

		public static bool IsShift;

		static KeyboardUtility()
		{
		}

		public static bool IsCtrlPressed()
		{
			return false;
		}

		public static bool IsAltPressed()
		{
			return false;
		}

		public static bool IsShiftPressed()
		{
			return false;
		}

		public static bool IsSpacePressed()
		{
			return false;
		}

		public static bool IsCancelKeyDown(KeyCode key)
		{
			return false;
		}

		public static bool IsFocusKeyDown(KeyCode key)
		{
			return false;
		}
	}
}
