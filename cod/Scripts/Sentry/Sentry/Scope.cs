using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public class Scope : IEventLike, IHasTags, IHasExtra
	{
		[CompilerGenerated]
		private sealed class _003CGetAllEventProcessors_003Ed__115 : IEnumerable<ISentryEventProcessor>, IEnumerable, IEnumerator<ISentryEventProcessor>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ISentryEventProcessor _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public Scope _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<ISentryEventProcessor> _003C_003E7__wrap1;

			ISentryEventProcessor IEnumerator<ISentryEventProcessor>.Current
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
			public _003CGetAllEventProcessors_003Ed__115(int _003C_003E1__state)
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

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ISentryEventProcessor> IEnumerable<ISentryEventProcessor>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetAllExceptionProcessors_003Ed__117 : IEnumerable<ISentryEventExceptionProcessor>, IEnumerable, IEnumerator<ISentryEventExceptionProcessor>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ISentryEventExceptionProcessor _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public Scope _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<ISentryEventExceptionProcessor> _003C_003E7__wrap1;

			ISentryEventExceptionProcessor IEnumerator<ISentryEventExceptionProcessor>.Current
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
			public _003CGetAllExceptionProcessors_003Ed__117(int _003C_003E1__state)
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

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ISentryEventExceptionProcessor> IEnumerable<ISentryEventExceptionProcessor>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetAllTransactionProcessors_003Ed__116 : IEnumerable<ISentryTransactionProcessor>, IEnumerable, IEnumerator<ISentryTransactionProcessor>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ISentryTransactionProcessor _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			[Nullable(0)]
			public Scope _003C_003E4__this;

			[Nullable(new byte[] { 0, 1 })]
			private IEnumerator<ISentryTransactionProcessor> _003C_003E7__wrap1;

			ISentryTransactionProcessor IEnumerator<ISentryTransactionProcessor>.Current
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
			public _003CGetAllTransactionProcessors_003Ed__116(int _003C_003E1__state)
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

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ISentryTransactionProcessor> IEnumerable<ISentryTransactionProcessor>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private readonly SentryOptions _003COptions_003Ek__BackingField;

		private readonly object _lastEventIdSync;

		private SentryId _lastEventId;

		private readonly object _evaluationSync;

		private bool _hasEvaluated;

		private readonly Lazy<ConcurrentBagLite<ISentryEventExceptionProcessor>> _lazyExceptionProcessors;

		private readonly Lazy<ConcurrentBagLite<ISentryEventProcessor>> _lazyEventProcessors;

		private readonly Lazy<ConcurrentBagLite<ISentryTransactionProcessor>> _lazyTransactionProcessors;

		[Nullable(2)]
		private SentryRequest _request;

		private readonly SentryContexts _contexts;

		[Nullable(2)]
		private SentryUser _user;

		[Nullable(2)]
		private string _fallbackTransactionName;

		[Nullable(new byte[] { 1, 2 })]
		private readonly AsyncLocal<ITransactionTracer> _transaction;

		[CompilerGenerated]
		private readonly SdkVersion _003CSdk_003Ek__BackingField;

		private readonly ConcurrentQueueLite<Breadcrumb> _breadcrumbs;

		[Nullable(new byte[] { 1, 1, 2 })]
		private readonly ConcurrentDictionary<string, object> _extra;

		private readonly ConcurrentDictionary<string, string> _tags;

		private readonly ConcurrentBagLite<SentryAttachment> _attachments;

		[Nullable(2)]
		private ISpan _span;

		private readonly ReaderWriterLockSlim _transactionLock;

		internal SentryOptions Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		internal bool Locked { get; set; }

		internal SentryId LastEventId
		{
			get
			{
				return default(SentryId);
			}
			set
			{
			}
		}

		internal bool HasEvaluated
		{
			get
			{
				return false;
			}
		}

		internal ConcurrentBagLite<ISentryEventExceptionProcessor> ExceptionProcessors
		{
			get
			{
				return null;
			}
		}

		internal ConcurrentBagLite<ISentryEventProcessor> EventProcessors
		{
			get
			{
				return null;
			}
		}

		internal ConcurrentBagLite<ISentryTransactionProcessor> TransactionProcessors
		{
			get
			{
				return null;
			}
		}

		public SentryLevel? Level { get; set; }

		public SentryRequest Request
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SentryContexts Contexts
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		[Nullable(new byte[] { 1, 2 })]
		internal Action<SentryUser> UserChanged
		{
			get
			{
				return null;
			}
		}

		public SentryUser User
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
		[field: Nullable(2)]
		public string Release
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Distribution
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Environment
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		public string TransactionName
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		[Nullable(2)]
		public ITransactionTracer Transaction
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		internal SentryPropagationContext PropagationContext { get; private set; }

		[Nullable(2)]
		[field: Nullable(2)]
		internal SessionUpdate SessionUpdate
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public SdkVersion Sdk
		{
			[CompilerGenerated]
			get
			{
				return _003CSdk_003Ek__BackingField;
			}
		}

		public IReadOnlyList<string> Fingerprint { get; set; }

		public IReadOnlyCollection<Breadcrumb> Breadcrumbs
		{
			get
			{
				return null;
			}
		}

		[Nullable(new byte[] { 1, 1, 2 })]
		public IReadOnlyDictionary<string, object> Extra
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<string, string> Tags
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyCollection<SentryAttachment> Attachments
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		public ISpan Span
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
			[NullableContext(2)]
			set
			{
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		internal event EventHandler<Scope> OnEvaluating
		{
			[CompilerGenerated]
			[param: Nullable(new byte[] { 2, 1 })]
			add
			{
			}
			[CompilerGenerated]
			[param: Nullable(new byte[] { 2, 1 })]
			remove
			{
			}
		}

		[NullableContext(2)]
		public Scope(SentryOptions options)
		{
		}

		[NullableContext(2)]
		internal Scope(SentryOptions options, SentryPropagationContext propagationContext)
		{
		}

		internal Scope()
		{
		}

		public void AddBreadcrumb(Breadcrumb breadcrumb)
		{
		}

		public void AddBreadcrumb(Breadcrumb breadcrumb, SentryHint hint)
		{
		}

		public void SetExtra(string key, [Nullable(2)] object value)
		{
		}

		public void SetTag(string key, string value)
		{
		}

		public void UnsetTag(string key)
		{
		}

		public void AddAttachment(SentryAttachment attachment)
		{
		}

		internal void SetPropagationContext(SentryPropagationContext propagationContext)
		{
		}

		public void Clear()
		{
		}

		public void ClearAttachments()
		{
		}

		public void ClearBreadcrumbs()
		{
		}

		public void Apply(IEventLike other)
		{
		}

		public void Apply(Scope other)
		{
		}

		public void Apply(object state)
		{
		}

		public Scope Clone()
		{
			return null;
		}

		internal void Evaluate()
		{
		}

		[IteratorStateMachine(typeof(_003CGetAllEventProcessors_003Ed__115))]
		public IEnumerable<ISentryEventProcessor> GetAllEventProcessors()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetAllTransactionProcessors_003Ed__116))]
		public IEnumerable<ISentryTransactionProcessor> GetAllTransactionProcessors()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CGetAllExceptionProcessors_003Ed__117))]
		public IEnumerable<ISentryEventExceptionProcessor> GetAllExceptionProcessors()
		{
			return null;
		}

		public void AddExceptionProcessor(ISentryEventExceptionProcessor processor)
		{
		}

		public void AddExceptionProcessors(IEnumerable<ISentryEventExceptionProcessor> processors)
		{
		}

		public void AddEventProcessor(ISentryEventProcessor processor)
		{
		}

		public void AddEventProcessor(Func<SentryEvent, SentryEvent> processor)
		{
		}

		public void AddEventProcessors(IEnumerable<ISentryEventProcessor> processors)
		{
		}

		public void AddTransactionProcessor(ISentryTransactionProcessor processor)
		{
		}

		public void AddTransactionProcessor([Nullable(new byte[] { 1, 1, 2 })] Func<SentryTransaction, SentryTransaction> processor)
		{
		}

		public void AddTransactionProcessors(IEnumerable<ISentryTransactionProcessor> processors)
		{
		}

		public void AddAttachment(Stream stream, string fileName, AttachmentType type = AttachmentType.Default, [Nullable(2)] string contentType = null)
		{
		}

		public void AddAttachment(byte[] data, string fileName, AttachmentType type = AttachmentType.Default, [Nullable(2)] string contentType = null)
		{
		}

		public void AddAttachment(string filePath, AttachmentType type = AttachmentType.Default, [Nullable(2)] string contentType = null)
		{
		}

		[NullableContext(2)]
		internal void ResetTransaction(ITransactionTracer expectedCurrentTransaction)
		{
		}
	}
}
