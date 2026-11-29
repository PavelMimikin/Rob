using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses;

public record StoreInfoResponse(StoreUserInfo User, string[] TransactionTiers)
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

	[JsonPropertyName("user")]
	[JsonRequired]
	public StoreUserInfo User { get; set; }

	[JsonPropertyName("transaction_tiers")]
	[JsonRequired]
	public string[] TransactionTiers { get; set; }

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
	public virtual bool Equals(StoreInfoResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected StoreInfoResponse(StoreInfoResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out StoreUserInfo User, out string[] TransactionTiers)
	{
		User = null;
		TransactionTiers = null;
	}
}
