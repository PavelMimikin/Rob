using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Game.Battle.Target;
using UnityEngine;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.EntityModel.SafeDoor
{
	public class SafeDoorView : MonoBehaviour
	{
		public enum EnumDrillState
		{
			Default = 0,
			DrillIdle = 1,
			DrillWorking = 2
		}

		[CompilerGenerated]
		private sealed class _003CCloseCoroutine_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delaySeconds;

			public SafeDoorView _003C_003E4__this;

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
			public _003CCloseCoroutine_003Ed__36(int _003C_003E1__state)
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

		private Coroutine _animationCoroutine;

		[field: SerializeField]
		public TargetObjectView TargetObjectView { get; set; }

		[field: SerializeField]
		public Transform OverlayPosition { get; private set; }

		[field: Space]
		[field: SerializeField]
		public AkRoomPortal RoomPortal { get; private set; }

		[field: SerializeField]
		public GameObject SoundEmitter { get; private set; }

		[field: Space]
		[field: SerializeField]
		public TweenGroup DoorAnim { get; private set; }

		[field: SerializeField]
		public StateGroup DrillState { get; private set; }

		[field: SerializeField]
		public TweenGroup DrillAnim { get; private set; }

		public bool IsAnimationPlaying
		{
			get
			{
				return false;
			}
		}

		public void SetDrillState(EnumDrillState enumDrillState)
		{
		}

		public void SetUnlockedState(bool isUnlocked)
		{
		}

		public void PlayOpenAnimation()
		{
		}

		public void PlayCloseAnimation(float delaySeconds)
		{
		}

		public void StopAnimation()
		{
		}

		[IteratorStateMachine(typeof(_003CCloseCoroutine_003Ed__36))]
		private IEnumerator CloseCoroutine(float delaySeconds)
		{
			return null;
		}
	}
}
