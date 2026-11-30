using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ColorTheme;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Utils.TweenAnimation;

namespace Game.Global.UI.Quests
{
	public class QuestEventView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CHideEvent_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public QuestEventView _003C_003E4__this;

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
			public _003CHideEvent_003Ed__22(int _003C_003E1__state)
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

		private Coroutine _hideEventCoroutine;

		private LocalizedString _eventDescriptionAdditiveParam;

		private int _progress;

		private int _maxProgress;

		private int _progressPopup;

		private long _timeLeft;

		[Header("Event")]
		[SerializeField]
		private GameObject _eventObject;

		[SerializeField]
		private QuestTouchGroupButton _eventTouchGroupButton;

		[SerializeField]
		private TweenGroup _eventShownTweenGroup;

		[SerializeField]
		private TweenGroup _eventHiddenTweenGroup;

		[SerializeField]
		private TweenGroup _eventTimeOverTweenGroup;

		[SerializeField]
		private LocalizeStringEvent _eventDescriptionText;

		[SerializeField]
		private TMP_Text _eventDescriptionTMPText;

		[SerializeField]
		private TextMeshProUGUI _eventTimerText;

		[SerializeField]
		private GraphicsPalette _eventIconPalette;

		[SerializeField]
		private Image _eventIcon;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void SetVisibleEvent(bool isShowing)
		{
		}

		public void HideEventImmediately()
		{
		}

		private void DeactivateEvent()
		{
		}

		private void SetActiveEventQuestButton(bool active)
		{
		}

		[IteratorStateMachine(typeof(_003CHideEvent_003Ed__22))]
		private IEnumerator HideEvent()
		{
			return null;
		}

		public void SetEventDescription(LocalizedString eventDescription, Sprite icon, PaletteColor iconColor)
		{
		}

		public void AddEventDescriptionAdditiveParam(LocalizedString eventDescriptionAdditiveParam)
		{
		}

		private void TryUpdateEventDescriptionWithLocalizedParam(string arg0)
		{
		}

		public void UpdateTimer(long time)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
