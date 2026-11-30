using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem
{
	public class DefaultInputActions : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
	{
		public struct PlayerActions
		{
			private DefaultInputActions m_Wrapper;

			public InputAction Move
			{
				get
				{
					return null;
				}
			}

			public InputAction Look
			{
				get
				{
					return null;
				}
			}

			public InputAction Fire
			{
				get
				{
					return null;
				}
			}

			public bool enabled
			{
				get
				{
					return false;
				}
			}

			public PlayerActions(DefaultInputActions wrapper)
			{
				m_Wrapper = null;
			}

			public InputActionMap Get()
			{
				return null;
			}

			public void Enable()
			{
			}

			public void Disable()
			{
			}

			public static implicit operator InputActionMap(PlayerActions set)
			{
				return null;
			}

			public void SetCallbacks(IPlayerActions instance)
			{
			}
		}

		public struct UIActions
		{
			private DefaultInputActions m_Wrapper;

			public InputAction Navigate
			{
				get
				{
					return null;
				}
			}

			public InputAction Submit
			{
				get
				{
					return null;
				}
			}

			public InputAction Cancel
			{
				get
				{
					return null;
				}
			}

			public InputAction Point
			{
				get
				{
					return null;
				}
			}

			public InputAction Click
			{
				get
				{
					return null;
				}
			}

			public InputAction ScrollWheel
			{
				get
				{
					return null;
				}
			}

			public InputAction MiddleClick
			{
				get
				{
					return null;
				}
			}

			public InputAction RightClick
			{
				get
				{
					return null;
				}
			}

			public InputAction TrackedDevicePosition
			{
				get
				{
					return null;
				}
			}

			public InputAction TrackedDeviceOrientation
			{
				get
				{
					return null;
				}
			}

			public bool enabled
			{
				get
				{
					return false;
				}
			}

			public UIActions(DefaultInputActions wrapper)
			{
				m_Wrapper = null;
			}

			public InputActionMap Get()
			{
				return null;
			}

			public void Enable()
			{
			}

			public void Disable()
			{
			}

			public static implicit operator InputActionMap(UIActions set)
			{
				return null;
			}

			public void SetCallbacks(IUIActions instance)
			{
			}
		}

		public interface IPlayerActions
		{
			void OnMove(InputAction.CallbackContext context);

			void OnLook(InputAction.CallbackContext context);

			void OnFire(InputAction.CallbackContext context);
		}

		public interface IUIActions
		{
			void OnNavigate(InputAction.CallbackContext context);

			void OnSubmit(InputAction.CallbackContext context);

			void OnCancel(InputAction.CallbackContext context);

			void OnPoint(InputAction.CallbackContext context);

			void OnClick(InputAction.CallbackContext context);

			void OnScrollWheel(InputAction.CallbackContext context);

			void OnMiddleClick(InputAction.CallbackContext context);

			void OnRightClick(InputAction.CallbackContext context);

			void OnTrackedDevicePosition(InputAction.CallbackContext context);

			void OnTrackedDeviceOrientation(InputAction.CallbackContext context);
		}

		[CompilerGenerated]
		private readonly InputActionAsset _003Casset_003Ek__BackingField;

		private readonly InputActionMap m_Player;

		private IPlayerActions m_PlayerActionsCallbackInterface;

		private readonly InputAction m_Player_Move;

		private readonly InputAction m_Player_Look;

		private readonly InputAction m_Player_Fire;

		private readonly InputActionMap m_UI;

		private IUIActions m_UIActionsCallbackInterface;

		private readonly InputAction m_UI_Navigate;

		private readonly InputAction m_UI_Submit;

		private readonly InputAction m_UI_Cancel;

		private readonly InputAction m_UI_Point;

		private readonly InputAction m_UI_Click;

		private readonly InputAction m_UI_ScrollWheel;

		private readonly InputAction m_UI_MiddleClick;

		private readonly InputAction m_UI_RightClick;

		private readonly InputAction m_UI_TrackedDevicePosition;

		private readonly InputAction m_UI_TrackedDeviceOrientation;

		private int m_KeyboardMouseSchemeIndex;

		private int m_GamepadSchemeIndex;

		private int m_TouchSchemeIndex;

		private int m_JoystickSchemeIndex;

		private int m_XRSchemeIndex;

		public InputActionAsset asset
		{
			[CompilerGenerated]
			get
			{
				return _003Casset_003Ek__BackingField;
			}
		}

		public InputBinding? bindingMask
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ReadOnlyArray<InputDevice>? devices
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public ReadOnlyArray<InputControlScheme> controlSchemes
		{
			get
			{
				return default(ReadOnlyArray<InputControlScheme>);
			}
		}

		public IEnumerable<InputBinding> bindings
		{
			get
			{
				return null;
			}
		}

		public PlayerActions Player
		{
			get
			{
				return default(PlayerActions);
			}
		}

		public UIActions UI
		{
			get
			{
				return default(UIActions);
			}
		}

		public InputControlScheme KeyboardMouseScheme
		{
			get
			{
				return default(InputControlScheme);
			}
		}

		public InputControlScheme GamepadScheme
		{
			get
			{
				return default(InputControlScheme);
			}
		}

		public InputControlScheme TouchScheme
		{
			get
			{
				return default(InputControlScheme);
			}
		}

		public InputControlScheme JoystickScheme
		{
			get
			{
				return default(InputControlScheme);
			}
		}

		public InputControlScheme XRScheme
		{
			get
			{
				return default(InputControlScheme);
			}
		}

		public void Dispose()
		{
		}

		public bool Contains(InputAction action)
		{
			return false;
		}

		public IEnumerator<InputAction> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Enable()
		{
		}

		public void Disable()
		{
		}

		public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
		{
			return null;
		}

		public int FindBinding(InputBinding bindingMask, out InputAction action)
		{
			action = null;
			return 0;
		}
	}
}
