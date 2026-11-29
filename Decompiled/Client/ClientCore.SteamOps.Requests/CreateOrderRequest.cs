using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Requests;

public record CreateOrderRequest(string Uid, string TransactionTier, string VirtualItemId, string Language, string Currency)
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

	[JsonPropertyName("uid")]
	[JsonRequired]
	public string Uid { get; set; }

	[JsonPropertyName("transaction_tier")]
	[JsonRequired]
	public string TransactionTier { get; set; }

	[JsonPropertyName("virtual_item_id")]
	[JsonRequired]
	public string VirtualItemId { get; set; }

	[JsonPropertyName("language")]
	[JsonRequired]
	public string Language { get; set; }

	[JsonPropertyName("currency")]
	public string Currency { get; set; }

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
	public virtual bool Equals(CreateOrderRequest? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected CreateOrderRequest(CreateOrderRequest original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string TransactionTier, out string VirtualItemId, out string Language, out string Currency)
	{
		Uid = null;
		TransactionTier = null;
		VirtualItemId = null;
		Language = null;
		Currency = null;
	}
}
