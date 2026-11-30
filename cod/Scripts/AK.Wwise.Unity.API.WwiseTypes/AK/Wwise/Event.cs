using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace AK.Wwise
{
	[Serializable]
	public class Event : BaseType
	{
		[CompilerGenerated]
		private sealed class _003CWaitForBankToBeLoaded_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameObject gameObject;

			public Event _003C_003E4__this;

			private object[] _003Cargs_003E5__2;

			private Type[] _003CargTypes_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CWaitForBankToBeLoaded_003Ed__10(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public WwiseEventReference WwiseObjectReference;

		private uint m_playingId;

		public uint PlayingId
		{
			get
			{
				return 0u;
			}
		}

		public override WwiseObjectReference ObjectReference
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override WwiseObjectType WwiseObjectType
		{
			get
			{
				return WwiseObjectType.None;
			}
		}

		private void VerifyPlayingID(uint playingId)
		{
		}

		[IteratorStateMachine(typeof(_003CWaitForBankToBeLoaded_003Ed__10))]
		public IEnumerator WaitForBankToBeLoaded(GameObject gameObject)
		{
			return null;
		}

		public uint Post(GameObject gameObject)
		{
			return 0u;
		}

		public uint Post(GameObject gameObject, CallbackFlags flags, AkCallbackManager.EventCallback callback, object cookie = null)
		{
			return 0u;
		}

		public uint Post(GameObject gameObject, uint flags, AkCallbackManager.EventCallback callback, object cookie = null)
		{
			return 0u;
		}

		public uint Post(ulong gameObjectId)
		{
			return 0u;
		}

		public void Stop(GameObject gameObject, int transitionDuration = 0, AkCurveInterpolation curveInterpolation = AkCurveInterpolation.AkCurveInterpolation_Linear)
		{
		}

		public void ExecuteAction(GameObject gameObject, AkActionOnEventType actionOnEventType, int transitionDuration, AkCurveInterpolation curveInterpolation)
		{
		}

		public void PostMIDI(GameObject gameObject, AkMIDIPostArray array)
		{
		}

		public void PostMIDI(GameObject gameObject, AkMIDIPostArray array, int count)
		{
		}

		public void StopMIDI(GameObject gameObject)
		{
		}

		public void StopMIDI()
		{
		}
	}
}
