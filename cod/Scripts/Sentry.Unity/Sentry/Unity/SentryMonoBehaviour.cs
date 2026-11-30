using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Sentry.Unity.Integrations;
using UnityEngine;

namespace Sentry.Unity
{
	[NullableContext(1)]
	[Nullable(0)]
	[AddComponentMenu(null)]
	public class SentryMonoBehaviour : MonoBehaviour, ISentryMonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAppHangHeartbeatCoroutine_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			[Nullable(0)]
			private object _003C_003E2__current;

			[Nullable(0)]
			public Action heartbeat;

			public TimeSpan interval;

			[Nullable(0)]
			private WaitForSecondsRealtime _003Cwait_003E5__2;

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
			public _003CAppHangHeartbeatCoroutine_003Ed__4(int _003C_003E1__state)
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

		private static readonly TimeSpan AppHangHeartbeatInterval;

		[Nullable(2)]
		private Coroutine _appHangHeartbeat;

		[Nullable(2)]
		private static SentryMonoBehaviour _instance;

		private const string AwakeSpanOrigin = "auto.ui.unity";

		private readonly ConcurrentQueue<IEnumerator> _coroutineQueue;

		internal bool _isRunning;

		[Nullable(2)]
		private IApplication _application;

		public static SentryMonoBehaviour Instance
		{
			get
			{
				return null;
			}
		}

		internal IApplication Application
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(2)]
		public event Action ApplicationResuming
		{
			[NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		[Nullable(2)]
		public event Action ApplicationPausing
		{
			[NullableContext(2)]
			[CompilerGenerated]
			add
			{
			}
			[NullableContext(2)]
			[CompilerGenerated]
			remove
			{
			}
		}

		public Coroutine StartAppHangHeartbeat(Action heartbeat)
		{
			return null;
		}

		internal Coroutine StartAppHangHeartbeat(Action heartbeat, TimeSpan interval)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CAppHangHeartbeatCoroutine_003Ed__4))]
		private IEnumerator AppHangHeartbeatCoroutine(Action heartbeat, TimeSpan interval)
		{
			return null;
		}

		public void StartAwakeSpan(MonoBehaviour monoBehaviour)
		{
		}

		public void FinishAwakeSpan()
		{
		}

		public void QueueCoroutine(IEnumerator routine)
		{
		}

		private void Update()
		{
		}

		public void UpdatePauseStatus(bool paused)
		{
		}

		internal void OnApplicationPause(bool pauseStatus)
		{
		}

		internal void OnApplicationFocus(bool hasFocus)
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void Awake()
		{
		}

		Coroutine ISentryMonoBehaviour.StartCoroutine(IEnumerator routine)
		{
			return null;
		}
	}
}
