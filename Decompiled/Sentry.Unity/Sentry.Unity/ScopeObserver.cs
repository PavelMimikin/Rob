namespace Sentry.Unity;

public abstract class ScopeObserver : IScopeObserver
{
	private readonly SentryOptions _options;

	private readonly string _name;

	public ScopeObserver(string name, SentryOptions options)
	{
	}

	public void AddBreadcrumb(Breadcrumb breadcrumb)
	{
	}

	public abstract void AddBreadcrumbImpl(Breadcrumb breadcrumb);

	public void SetExtra(string key, object? value)
	{
	}

	public abstract void SetExtraImpl(string key, string? value);

	public void SetTag(string key, string value)
	{
	}

	public abstract void SetTagImpl(string key, string value);

	public void UnsetTag(string key)
	{
	}

	public abstract void UnsetTagImpl(string key);

	public void SetUser(SentryUser? user)
	{
	}

	public abstract void SetUserImpl(SentryUser user);

	public abstract void UnsetUserImpl();

	public void SetTrace(SentryId traceId, SpanId spanId)
	{
	}

	public abstract void SetTraceImpl(SentryId traceId, SpanId spanId);

	public void AddAttachment(SentryAttachment attachment)
	{
	}

	public abstract void AddFileAttachmentImpl(string filePath, string fileName, string? contentType);

	public abstract void AddByteAttachmentImpl(byte[] data, string fileName, string? contentType);

	public void ClearAttachments()
	{
	}

	public abstract void ClearAttachmentsImpl();
}
