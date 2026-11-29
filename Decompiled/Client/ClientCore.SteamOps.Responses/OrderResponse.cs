using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses;

public record OrderResponse(long OrderId, long TransactionId)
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

	[JsonPropertyName("order_id")]
	[JsonRequired]
	public long OrderId { get; set; }

	[JsonPropertyName("transaction_id")]
	[JsonRequired]
	public long TransactionId { get; set; }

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
	public virtual bool Equals(OrderResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected OrderResponse(OrderResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out long OrderId, out long TransactionId)
	{
		OrderId = default;
		TransactionId = default;
	}
}
