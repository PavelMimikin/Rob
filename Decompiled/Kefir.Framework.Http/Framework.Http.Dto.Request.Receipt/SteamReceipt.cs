using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt;

public record SteamReceipt(uint ItemId, ulong OrderId, ulong TransactionId, string? VirtualItemId)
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

	[JsonPropertyName("item_id")]
	[JsonRequired]
	public uint ItemId { get; set; }

	[JsonPropertyName("order_id")]
	[JsonRequired]
	public ulong OrderId { get; set; }

	[JsonPropertyName("transaction_id")]
	[JsonRequired]
	public ulong TransactionId { get; set; }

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
	public virtual bool Equals(SteamReceipt? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected SteamReceipt(SteamReceipt original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out uint ItemId, out ulong OrderId, out ulong TransactionId, out string? VirtualItemId)
	{
		ItemId = default;
		OrderId = default;
		TransactionId = default;
		VirtualItemId = null;
	}
}
