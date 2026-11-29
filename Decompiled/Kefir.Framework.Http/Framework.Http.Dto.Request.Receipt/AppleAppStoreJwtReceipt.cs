using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt;

public record AppleAppStoreJwtReceipt(string Payload, string? VirtualItemId)
{
	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[JsonPropertyName("payload")]
	[JsonRequired]
	public string Payload { get; set; }

	[JsonPropertyName("virtual_item_id")]
	public string? VirtualItemId { get; set; }

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder)
	{
		return false;
	}

	[CompilerGenerated]
	public virtual bool Equals(AppleAppStoreJwtReceipt? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected AppleAppStoreJwtReceipt(AppleAppStoreJwtReceipt original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Payload, out string? VirtualItemId)
	{
		Payload = null;
		VirtualItemId = null;
	}
}
