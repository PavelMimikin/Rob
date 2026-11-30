using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Sentry.Protocol;

namespace Sentry.Internal
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class NoOpTransaction : NoOpSpan, ITransactionTracer, ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan, IDisposable
	{
		[CompilerGenerated]
		private static readonly ITransactionTracer _003CInstance_003Ek__BackingField;

		public new static ITransactionTracer Instance
		{
			[CompilerGenerated]
			get
			{
				return _003CInstance_003Ek__BackingField;
			}
		}

		public SdkVersion Sdk
		{
			get
			{
				return null;
			}
		}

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

		public TransactionNameSource NameSource
		{
			get
			{
				return TransactionNameSource.Custom;
			}
		}

		[Nullable(2)]
		public string Distribution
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

		[Nullable(2)]
		public string Platform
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
		public string Release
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
		public string Environment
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

		public virtual IReadOnlyCollection<ISpan> Spans
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyCollection<Breadcrumb> Breadcrumbs
		{
			get
			{
				return null;
			}
		}

		protected NoOpTransaction()
		{
		}

		[NullableContext(2)]
		public ISpan GetLastActiveSpan()
		{
			return null;
		}

		public void AddBreadcrumb(Breadcrumb breadcrumb)
		{
		}
	}
}
