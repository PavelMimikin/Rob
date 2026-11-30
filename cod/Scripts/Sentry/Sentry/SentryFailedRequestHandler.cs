using System.Net.Http;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class SentryFailedRequestHandler : ISentryFailedRequestHandler
	{
		[CompilerGenerated]
		private readonly IHub _003CHub_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SentryOptions _003COptions_003Ek__BackingField;

		protected IHub Hub
		{
			[CompilerGenerated]
			get
			{
				return _003CHub_003Ek__BackingField;
			}
		}

		protected SentryOptions Options
		{
			[CompilerGenerated]
			get
			{
				return _003COptions_003Ek__BackingField;
			}
		}

		internal SentryFailedRequestHandler(IHub hub, SentryOptions options)
		{
		}

		protected internal abstract void DoEnsureSuccessfulResponse(HttpRequestMessage request, HttpResponseMessage response);

		public void HandleResponse(HttpResponseMessage response)
		{
		}
	}
}
