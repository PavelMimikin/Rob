using System;

namespace Sentry;

internal sealed class Dsn
{
	public string Source { get; }

	public string ProjectId { get; }

	public string? Path { get; }

	public string? SecretKey { get; }

	public string PublicKey { get; }

	private Uri ApiBaseUri { get; }

	public string? OrgId { get; internal set; }

	private Dsn(string source, string projectId, string? path, string? secretKey, string publicKey, Uri apiBaseUri, string? orgId = null)
	{
	}

	public Uri GetStoreEndpointUri()
	{
		return null;
	}

	public Uri GetEnvelopeEndpointUri()
	{
		return null;
	}

	public Uri GetOtlpTracesEndpointUri()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool IsDisabled(string? dsn)
	{
		return false;
	}

	public static Dsn Parse(string dsn)
	{
		return null;
	}

	public static Dsn? TryParse(string? dsn)
	{
		return null;
	}
}
