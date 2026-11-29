using System.Collections.Generic;

namespace Sentry;

public class SentryHint
{
	private readonly SentryOptions? _options;

	private readonly List<SentryAttachment> _attachments;

	private Dictionary<string, object?>? _items;

	public ICollection<SentryAttachment> Attachments => null;

	public IDictionary<string, object?> Items => null;

	public SentryHint()
	{
	}

	internal SentryHint(SentryOptions? options)
	{
	}

	public SentryHint(string key, object? value)
	{
	}

	internal void AddAttachmentsFromScope(Scope scope)
	{
	}

	public void AddAttachment(string filePath, AttachmentType type = AttachmentType.Default, string? contentType = null)
	{
	}

	public void AddAttachment(byte[] data, string fileName, AttachmentType type = AttachmentType.Default, string? contentType = null)
	{
	}

	public static SentryHint WithAttachments(params SentryAttachment[] attachments)
	{
		return null;
	}

	public static SentryHint WithAttachments(IEnumerable<SentryAttachment> attachments)
	{
		return null;
	}
}
