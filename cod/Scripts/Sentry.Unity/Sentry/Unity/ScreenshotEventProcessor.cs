using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	public class ScreenshotEventProcessor : ISentryEventProcessor
	{
		[CompilerGenerated]
		private sealed class _003CCaptureScreenshotCoroutine_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(0)]
			private object _003C_003E2__current;

			[Nullable(0)]
			public ScreenshotEventProcessor _003C_003E4__this;

			[Nullable(0)]
			public SentryEvent @event;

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
			public _003CCaptureScreenshotCoroutine_003Ed__6(int _003C_003E1__state)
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

		private readonly SentryUnityOptions _options;

		private readonly ISentryMonoBehaviour _sentryMonoBehaviour;

		private int _isCapturingScreenshot;

		public ScreenshotEventProcessor(SentryUnityOptions sentryOptions)
		{
		}

		internal ScreenshotEventProcessor(SentryUnityOptions sentryOptions, ISentryMonoBehaviour sentryMonoBehaviour)
		{
		}

		public SentryEvent Process(SentryEvent @event)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CCaptureScreenshotCoroutine_003Ed__6))]
		internal IEnumerator CaptureScreenshotCoroutine(SentryEvent @event)
		{
			return null;
		}

		internal virtual Texture2D CreateNewScreenshotTexture2D(SentryUnityOptions options)
		{
			return null;
		}

		internal virtual void CaptureAttachment(SentryId eventId, SentryAttachment attachment)
		{
		}

		internal virtual YieldInstruction WaitForEndOfFrame()
		{
			return null;
		}
	}
}
