using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class SentryHttpFailedRequestHandler : SentryFailedRequestHandler
	{
		public const string MechanismType = "SentryHttpFailedRequestHandler";

		internal SentryHttpFailedRequestHandler(IHub hub, SentryOptions options)
			: base(null, null)
		{
		}

		protected internal override void DoEnsureSuccessfulResponse([NotNull] HttpRequestMessage request, [NotNull] HttpResponseMessage response)
		{
		}
	}
}
