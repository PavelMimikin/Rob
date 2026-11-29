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

namespace Sentry;

public class Scope : IEventLike, IHasTags, IHasExtra
{
	[CompilerGenerated]
	private sealed class _003CGetAllEventProcessors_003Ed__115 : IEnumerable<ISentryEventProcessor>, IEnumerable, IEnumerator<ISentryEventProcessor>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private ISentryEventProcessor _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Scope _003C_003E4__this;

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

		public Scope _003C_003E4__this;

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

		public Scope _003C_003E4__this;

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

	private readonly object _lastEventIdSync;

	private SentryId _lastEventId;

	private readonly object _evaluationSync;

	private bool _hasEvaluated;

	private readonly Lazy<ConcurrentBagLite<ISentryEventExceptionProcessor>> _lazyExceptionProcessors;

	private readonly Lazy<ConcurrentBagLite<ISentryEventProcessor>> _lazyEventProcessors;

	private readonly Lazy<ConcurrentBagLite<ISentryTransactionProcessor>> _lazyTransactionProcessors;

	[CompilerGenerated]
	private EventHandler<Scope>? m_OnEvaluating;

	private SentryRequest? _request;

	private readonly SentryContexts _contexts;

	private SentryUser? _user;

	private string? _fallbackTransactionName;

	private readonly AsyncLocal<ITransactionTracer?> _transaction;

	private readonly ConcurrentQueueLite<Breadcrumb> _breadcrumbs;

	private readonly ConcurrentDictionary<string, object?> _extra;

	private readonly ConcurrentDictionary<string, string> _tags;

	private readonly ConcurrentBagLite<SentryAttachment> _attachments;

	private ISpan? _span;

	private readonly ReaderWriterLockSlim _transactionLock;

	internal SentryOptions Options { get; }

	internal bool Locked { get; set; }

	internal SentryId LastEventId
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal bool HasEvaluated => false;

	internal ConcurrentBagLite<ISentryEventExceptionProcessor> ExceptionProcessors => null;

	internal ConcurrentBagLite<ISentryEventProcessor> EventProcessors => null;

	internal ConcurrentBagLite<ISentryTransactionProcessor> TransactionProcessors => null;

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

	internal Action<SentryUser?> UserChanged => null;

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

	public string? Release { get; set; }

	public string? Distribution { get; set; }

	public string? Environment { get; set; }

	public string? TransactionName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ITransactionTracer? Transaction
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal SentryPropagationContext PropagationContext { get; private set; }

	internal SessionUpdate? SessionUpdate { get; set; }

	public SdkVersion Sdk { get; }

	public IReadOnlyList<string> Fingerprint { get; set; }

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs => null;

	public IReadOnlyDictionary<string, object?> Extra => null;

	public IReadOnlyDictionary<string, string> Tags => null;

	public IReadOnlyCollection<SentryAttachment> Attachments => null;

	public ISpan? Span
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal event EventHandler<Scope>? OnEvaluating
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public Scope(SentryOptions? options)
	{
	}

	internal Scope(SentryOptions? options, SentryPropagationContext? propagationContext)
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

	public void SetExtra(string key, object? value)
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

	public void AddTransactionProcessor(Func<SentryTransaction, SentryTransaction?> processor)
	{
	}

	public void AddTransactionProcessors(IEnumerable<ISentryTransactionProcessor> processors)
	{
	}

	public void AddAttachment(Stream stream, string fileName, AttachmentType type = AttachmentType.Default, string? contentType = null)
	{
	}

	public void AddAttachment(byte[] data, string fileName, AttachmentType type = AttachmentType.Default, string? contentType = null)
	{
	}

	public void AddAttachment(string filePath, AttachmentType type = AttachmentType.Default, string? contentType = null)
	{
	}

	internal void ResetTransaction(ITransactionTracer? expectedCurrentTransaction)
	{
	}
}
