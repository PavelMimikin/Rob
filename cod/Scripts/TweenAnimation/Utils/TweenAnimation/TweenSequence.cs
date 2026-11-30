using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils.TweenAnimation
{
	public class TweenSequence : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CPlayCoroutine_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TweenSequence _003C_003E4__this;

			private int _003CcurrentIndex_003E5__2;

			private TweenGroup _003CplayingTween_003E5__3;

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
			public _003CPlayCoroutine_003Ed__10(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CPlayImmediatelyCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TweenSequence _003C_003E4__this;

			private int _003Ci_003E5__2;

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
			public _003CPlayImmediatelyCoroutine_003Ed__12(int _003C_003E1__state)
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
		private bool _autoPlay;

		[SerializeField]
		private List<TweenGroup> _tweens;

		private int _current;

		private Coroutine _coroutine;

		[field: SerializeField]
		public bool AutoKill { get; private set; }

		private void OnEnable()
		{
		}

		public void Play()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayCoroutine_003Ed__10))]
		private IEnumerator PlayCoroutine()
		{
			return null;
		}

		public void PlayImmediately()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayImmediatelyCoroutine_003Ed__12))]
		private IEnumerator PlayImmediatelyCoroutine()
		{
			return null;
		}

		public void Stop()
		{
		}

		public void ResetAnimation()
		{
		}

		public bool IsPlaying()
		{
			return false;
		}
	}
}
