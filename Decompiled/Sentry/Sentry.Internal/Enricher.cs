using System;
using Sentry.Protocol;

namespace Sentry.Internal;

internal class Enricher
{
	internal const string DefaultIpAddress = "{{auto}}";

	private readonly SentryOptions _options;

	private readonly Lazy<Runtime> _runtimeLazy;

	public Enricher(SentryOptions options)
	{
	}

	public void Apply(IEventLike eventLike)
	{
	}

	public void Apply(SentryCheckIn checkIn)
	{
	}
}
