using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt;

public record SamsungReceipt(string PurchaseId, string? VirtualItemId)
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

	[JsonPropertyName("purchase_id")]
	[JsonRequired]
	public string PurchaseId { get; set; }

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
	public virtual bool Equals(SamsungReceipt? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SamsungReceipt(SamsungReceipt original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string PurchaseId, out string? VirtualItemId)
	{
		PurchaseId = null;
		VirtualItemId = null;
	}
}
