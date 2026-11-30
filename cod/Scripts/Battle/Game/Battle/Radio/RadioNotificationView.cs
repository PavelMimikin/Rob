using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Core;
using Models.References.Radio;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.Radio
{
	public class RadioNotificationView : MonoBehaviour
	{
		private enum AnimationState
		{
			None = 0,
			Show = 1,
			Wait = 2,
			Hide = 3
		}

		[CompilerGenerated]
		private sealed class _003CHideNotification_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RadioNotificationView _003C_003E4__this;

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
			public _003CHideNotification_003Ed__16(int _003C_003E1__state)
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
		private sealed class _003CShowNotification_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RadioNotificationView _003C_003E4__this;

			public IScheduler scheduler;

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
			public _003CShowNotification_003Ed__15(int _003C_003E1__state)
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
		private sealed class _003CWaitTime_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RadioNotificationView _003C_003E4__this;

			public IScheduler scheduler;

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
			public _003CWaitTime_003Ed__14(int _003C_003E1__state)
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
		private Image _icon;

		[SerializeField]
		private LocalizeStringEvent _name;

		[SerializeField]
		private StateGroup _stateGroup;

		[SerializeField]
		private AlphaCanvasGroupTweenAnimation _alphaTween;

		[SerializeField]
		private LocalizedString _disableText;

		[SerializeField]
		private float _waitTime;

		private RadioStationDescription _currentStation;

		private AnimationState _animationState;

		private Coroutine _currentCoroutine;

		private IScheduler _scheduler;

		public void ShowStation(RadioStationDescription station, RadioStationViewDescription stationViewDescription, LocalizedString disableText, IScheduler scheduler)
		{
		}

		public void Hide()
		{
		}

		private void StopAll()
		{
		}

		[IteratorStateMachine(typeof(_003CWaitTime_003Ed__14))]
		private IEnumerator WaitTime(IScheduler scheduler)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CShowNotification_003Ed__15))]
		private IEnumerator ShowNotification(IScheduler scheduler)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CHideNotification_003Ed__16))]
		private IEnumerator HideNotification()
		{
			return null;
		}

		private void SwitchStationView(RadioStationDescription station, RadioStationViewDescription stationViewDescription, LocalizedString disableText)
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDisable()
		{
		}
	}
}
