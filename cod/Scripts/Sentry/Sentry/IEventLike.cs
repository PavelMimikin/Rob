using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	public interface IEventLike : IHasTags, IHasExtra
	{
		IReadOnlyCollection<Breadcrumb> Breadcrumbs { get; }

		[Nullable(2)]
		string Distribution
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		SentryLevel? Level { get; set; }

		SentryRequest Request { get; set; }

		SentryContexts Contexts { get; set; }

		SentryUser User { get; set; }

		[Nullable(2)]
		string Release
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		string Environment
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		string TransactionName
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		SdkVersion Sdk { get; }

		IReadOnlyList<string> Fingerprint { get; set; }

		void AddBreadcrumb(Breadcrumb breadcrumb);
	}
}
