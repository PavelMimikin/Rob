using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem.LowLevel;

namespace UnityEngine.InputSystem.Utilities
{
	public sealed class InputActionTrace : IEnumerable<InputActionTrace.ActionEventPtr>, IEnumerable, IDisposable
	{
		public struct ActionEventPtr
		{
			internal InputActionState m_State;

			internal unsafe ActionEvent* m_Ptr;

			public InputAction action
			{
				get
				{
					return null;
				}
			}

			public InputActionPhase phase
			{
				get
				{
					return InputActionPhase.Disabled;
				}
			}

			public InputControl control
			{
				get
				{
					return null;
				}
			}

			public IInputInteraction interaction
			{
				get
				{
					return null;
				}
			}

			public double time
			{
				get
				{
					return 0.0;
				}
			}

			public double startTime
			{
				get
				{
					return 0.0;
				}
			}

			public double duration
			{
				get
				{
					return 0.0;
				}
			}

			public int valueSizeInBytes
			{
				get
				{
					return 0;
				}
			}

			public object ReadValueAsObject()
			{
				return null;
			}

			public unsafe void ReadValue(void* buffer, int bufferSize)
			{
			}

			public TValue ReadValue<TValue>() where TValue : struct
			{
				return default(TValue);
			}

			public override string ToString()
			{
				return null;
			}
		}

		private struct Enumerator : IEnumerator<ActionEventPtr>, IEnumerator, IDisposable
		{
			private readonly InputActionTrace m_Trace;

			private unsafe readonly ActionEvent* m_Buffer;

			private readonly int m_EventCount;

			private unsafe ActionEvent* m_CurrentEvent;

			private int m_CurrentIndex;

			public ActionEventPtr Current
			{
				get
				{
					return default(ActionEventPtr);
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return null;
				}
			}

			public unsafe Enumerator(InputActionTrace trace)
			{
				m_Trace = null;
				m_Buffer = null;
				m_EventCount = 0;
				m_CurrentEvent = null;
				m_CurrentIndex = 0;
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}

			public void Dispose()
			{
			}
		}

		private bool m_SubscribedToAll;

		private bool m_OnActionChangeHooked;

		private InlinedArray<InputAction> m_SubscribedActions;

		private InlinedArray<InputActionMap> m_SubscribedActionMaps;

		private InputEventBuffer m_EventBuffer;

		private InlinedArray<InputActionState> m_ActionMapStates;

		private InlinedArray<InputActionState> m_ActionMapStateClones;

		private Action<InputAction.CallbackContext> m_CallbackDelegate;

		private Action<object, InputActionChange> m_ActionChangeDelegate;

		public InputEventBuffer buffer
		{
			get
			{
				return default(InputEventBuffer);
			}
		}

		public int count
		{
			get
			{
				return 0;
			}
		}

		public InputActionTrace()
		{
		}

		public InputActionTrace(InputAction action)
		{
		}

		public InputActionTrace(InputActionMap actionMap)
		{
		}

		public void SubscribeToAll()
		{
		}

		public void UnsubscribeFromAll()
		{
		}

		public void SubscribeTo(InputAction action)
		{
		}

		public void SubscribeTo(InputActionMap actionMap)
		{
		}

		public void UnsubscribeFrom(InputAction action)
		{
		}

		public void UnsubscribeFrom(InputActionMap actionMap)
		{
		}

		public void RecordAction(InputAction.CallbackContext context)
		{
		}

		public void Clear()
		{
		}

		~InputActionTrace()
		{
		}

		public override string ToString()
		{
			return null;
		}

		public void Dispose()
		{
		}

		private void DisposeInternal()
		{
		}

		public IEnumerator<ActionEventPtr> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private void HookOnActionChange()
		{
		}

		private void UnhookOnActionChange()
		{
		}

		private void OnActionChange(object actionOrMapOrAsset, InputActionChange change)
		{
		}

		private void CloneActionStateBeforeBindingsChange(InputActionMap actionMap)
		{
		}
	}
}
