using System;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem
{
	[InputControlLayout(stateType = typeof(KeyboardState), isGenericTypeOfDevice = true)]
	public class Keyboard : InputDevice, ITextInputReceiver, IEventPreProcessor
	{
		public const int KeyCount = 110;

		internal const int ExtendedKeyCount = 126;

		private InlinedArray<Action<char>> m_TextInputListeners;

		private string m_KeyboardLayoutName;

		private KeyControl[] m_Keys;

		private InlinedArray<Action<IMECompositionString>> m_ImeCompositionListeners;

		public string keyboardLayout
		{
			get
			{
				return null;
			}
			protected set
			{
			}
		}

		public AnyKeyControl anyKey { get; protected set; }

		public KeyControl spaceKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl enterKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl tabKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl backquoteKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl quoteKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl semicolonKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl commaKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl periodKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl slashKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl backslashKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftBracketKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightBracketKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl minusKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl equalsKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl aKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl bKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl cKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl dKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl eKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl fKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl gKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl hKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl iKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl jKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl kKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl lKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl mKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl nKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl oKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl pKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl qKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl sKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl tKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl uKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl vKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl wKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl xKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl yKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl zKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit1Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit2Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit3Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit4Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit5Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit6Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit7Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit8Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit9Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl digit0Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftShiftKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightShiftKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftAltKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightAltKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftCtrlKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightCtrlKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftMetaKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightMetaKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftWindowsKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightWindowsKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftAppleKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightAppleKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftCommandKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightCommandKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl contextMenuKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl escapeKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl leftArrowKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl rightArrowKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl upArrowKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl downArrowKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl backspaceKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl pageDownKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl pageUpKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl homeKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl endKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl insertKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl deleteKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl capsLockKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl scrollLockKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numLockKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl printScreenKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl pauseKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadEnterKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadDivideKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadMultiplyKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadMinusKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadPlusKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadPeriodKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpadEqualsKey
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad0Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad1Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad2Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad3Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad4Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad5Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad6Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad7Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad8Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl numpad9Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f1Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f2Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f3Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f4Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f5Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f6Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f7Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f8Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f9Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f10Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f11Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f12Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl oem1Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl oem2Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl oem3Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl oem4Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl oem5Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f13Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f14Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f15Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f16Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f17Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f18Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f19Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f20Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f21Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f22Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f23Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl f24Key
		{
			get
			{
				return null;
			}
		}

		public KeyControl mediaPlayPause
		{
			get
			{
				return null;
			}
		}

		public KeyControl mediaRewind
		{
			get
			{
				return null;
			}
		}

		public KeyControl mediaForward
		{
			get
			{
				return null;
			}
		}

		public ButtonControl shiftKey { get; protected set; }

		public ButtonControl ctrlKey { get; protected set; }

		public ButtonControl altKey { get; protected set; }

		public ButtonControl imeSelected { get; protected set; }

		public KeyControl this[Key key]
		{
			get
			{
				return null;
			}
		}

		public ReadOnlyArray<KeyControl> allKeys
		{
			get
			{
				return default(ReadOnlyArray<KeyControl>);
			}
		}

		public static Keyboard current { get; private set; }

		protected KeyControl[] keys
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event Action<char> onTextInput
		{
			add
			{
			}
			remove
			{
			}
		}

		public event Action<IMECompositionString> onIMECompositionChange
		{
			add
			{
			}
			remove
			{
			}
		}

		public void SetIMEEnabled(bool enabled)
		{
		}

		public void SetIMECursorPosition(Vector2 position)
		{
		}

		public override void MakeCurrent()
		{
		}

		protected override void OnRemoved()
		{
		}

		protected override void FinishSetup()
		{
		}

		protected override void RefreshConfiguration()
		{
		}

		public void OnTextInput(char character)
		{
		}

		public KeyControl FindKeyOnCurrentKeyboardLayout(string displayName)
		{
			return null;
		}

		public void OnIMECompositionChanged(IMECompositionString compositionString)
		{
		}

		bool IEventPreProcessor.PreProcessEvent(InputEventPtr currentEventPtr)
		{
			return false;
		}
	}
}
