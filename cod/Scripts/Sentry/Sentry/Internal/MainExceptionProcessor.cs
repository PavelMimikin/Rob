using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;
using Sentry.Protocol;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class MainExceptionProcessor : ISentryEventExceptionProcessor
	{
		[NullableContext(0)]
		private class Counter
		{
			private int _value;

			public int GetNextValue()
			{
				return 0;
			}
		}

		[CompilerGenerated]
		private sealed class _003CWalkExceptions_003Ed__12 : IEnumerable<SentryException>, IEnumerable, IEnumerator<SentryException>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private SentryException _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			private Exception exception;

			[Nullable(0)]
			public Exception _003C_003E3__exception;

			[Nullable(0)]
			private Counter counter;

			[Nullable(0)]
			public Counter _003C_003E3__counter;

			[Nullable(0)]
			public MainExceptionProcessor _003C_003E4__this;

			private int? parentId;

			public int? _003C_003E3__parentId;

			[Nullable(0)]
			private string source;

			[Nullable(0)]
			public string _003C_003E3__source;

			[Nullable(0)]
			private Exception _003Cex_003E5__2;

			private int _003Cid_003E5__3;

			[Nullable(0)]
			private AggregateException _003Caex_003E5__4;

			private int _003Ci_003E5__5;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<SentryException> _003C_003E7__wrap5;

			SentryException IEnumerator<SentryException>.Current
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
			public _003CWalkExceptions_003Ed__12(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<SentryException> IEnumerable<SentryException>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private const string ExceptionDataKeyPrefix = "sentry:";

		internal const string ExceptionDataTagKey = "sentry:tag:";

		internal const string ExceptionDataContextKey = "sentry:context:";

		private readonly SentryOptions _options;

		[CompilerGenerated]
		private readonly Func<ISentryStackTraceFactory> _003CSentryStackTraceFactoryAccessor_003Ek__BackingField;

		internal Func<ISentryStackTraceFactory> SentryStackTraceFactoryAccessor
		{
			[CompilerGenerated]
			get
			{
				return _003CSentryStackTraceFactoryAccessor_003Ek__BackingField;
			}
		}

		public MainExceptionProcessor(SentryOptions options, Func<ISentryStackTraceFactory> sentryStackTraceFactoryAccessor)
		{
		}

		public void Process(Exception exception, SentryEvent sentryEvent)
		{
		}

		internal IReadOnlyList<SentryException> CreateSentryExceptions(Exception exception)
		{
			return null;
		}

		private IEnumerable<SentryException> WalkExceptions(Exception exception)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CWalkExceptions_003Ed__12))]
		private IEnumerable<SentryException> WalkExceptions(Exception exception, Counter counter, int? parentId, [Nullable(2)] string source)
		{
			return null;
		}

		private static void MoveExceptionDataToEvent(SentryEvent sentryEvent, IEnumerable<SentryException> sentryExceptions)
		{
		}

		private SentryException BuildSentryException(Exception exception, int id, int? parentId, [Nullable(2)] string source)
		{
			return null;
		}

		private static Mechanism GetMechanism(Exception exception, int id, int? parentId, [Nullable(2)] string source)
		{
			return null;
		}
	}
}
