using System;
using System.Collections.Generic;
using Sentry.Protocol;

namespace Sentry.Internal;

internal class NoOpTransaction : NoOpSpan, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
{
	public new static ITransactionTracer Instance { get; }

	public SdkVersion Sdk => null;

	public virtual string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool? IsParentSampled
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public TransactionNameSource NameSource => TransactionNameSource.Custom;

	public string? Distribution
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SentryLevel? Level
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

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

	public string? Platform
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Release
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string? Environment
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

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

	public IReadOnlyList<string> Fingerprint
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual IReadOnlyCollection<ISpan> Spans => null;

	public IReadOnlyCollection<Breadcrumb> Breadcrumbs => null;

	protected NoOpTransaction()
	{
	}

	public ISpan? GetLastActiveSpan()
	{
		return null;
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb)
	{
	}
}
