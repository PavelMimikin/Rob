using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.Ghl;

public record LoginResponse(string AuthToken)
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

	[JsonPropertyName("auth_token")]
	[JsonRequired]
	public string AuthToken { get; set; }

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
	public virtual bool Equals(LoginResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LoginResponse(LoginResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string AuthToken)
	{
		AuthToken = null;
	}
}
