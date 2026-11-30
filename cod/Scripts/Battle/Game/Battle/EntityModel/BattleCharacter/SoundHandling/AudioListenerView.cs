using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.SoundHandling
{
	public class AudioListenerView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CSetDistanceProbeCoroutine_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AudioListenerView _003C_003E4__this;

			public AkGameObj target;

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
			public _003CSetDistanceProbeCoroutine_003Ed__4(int _003C_003E1__state)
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

		[SerializeField]
		private AkListenerDistanceProbe _distanceProbe;

		private Coroutine _updateDistanceTargetCoroutine;

		private void Awake()
		{
		}

		public void SetDistanceProbeTarget(AkGameObj target)
		{
		}

		[IteratorStateMachine(typeof(_003CSetDistanceProbeCoroutine_003Ed__4))]
		private IEnumerator SetDistanceProbeCoroutine(AkGameObj target)
		{
			return null;
		}
	}
}
