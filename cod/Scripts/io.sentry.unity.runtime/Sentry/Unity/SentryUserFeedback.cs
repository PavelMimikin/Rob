using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Sentry.Unity
{
	public class SentryUserFeedback : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CHideFormAndCaptureFeedback_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SentryUserFeedback _003C_003E4__this;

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
			public _003CHideFormAndCaptureFeedback_003Ed__12(int _003C_003E1__state)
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
		private GameObject _feedbackForm;

		[SerializeField]
		private GameObject _openFeedbackButton;

		[SerializeField]
		private Button _sendFeedbackButton;

		[SerializeField]
		private InputField _name;

		[SerializeField]
		private InputField _email;

		[SerializeField]
		private InputField _description;

		[SerializeField]
		private Toggle _addScreenshot;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void ShowFeedbackForm()
		{
		}

		public void ResetUserFeedback()
		{
		}

		public void SendFeedback()
		{
		}

		[IteratorStateMachine(typeof(_003CHideFormAndCaptureFeedback_003Ed__12))]
		private IEnumerator HideFormAndCaptureFeedback()
		{
			return null;
		}

		private void ResetFormInputs()
		{
		}
	}
}
