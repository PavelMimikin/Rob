using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response;

public record ForwardTokenResponse(string Token)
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

	[JsonPropertyName("token")]
	[JsonRequired]
	public string Token { get; set; }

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
	public virtual bool Equals(ForwardTokenResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected ForwardTokenResponse(ForwardTokenResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Token)
	{
		Token = null;
	}
}
