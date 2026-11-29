using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses;

public record StoreUserInfo(string State, string Country, string Currency, string Status)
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

	[JsonPropertyName("state")]
	[JsonRequired]
	public string State { get; set; }

	[JsonPropertyName("country")]
	[JsonRequired]
	public string Country { get; set; }

	[JsonPropertyName("currency")]
	[JsonRequired]
	public string Currency { get; set; }

	[JsonPropertyName("status")]
	[JsonRequired]
	public string Status { get; set; }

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
	public virtual bool Equals(StoreUserInfo? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected StoreUserInfo(StoreUserInfo original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string State, out string Country, out string Currency, out string Status)
	{
		State = null;
		Country = null;
		Currency = null;
		Status = null;
	}
}
