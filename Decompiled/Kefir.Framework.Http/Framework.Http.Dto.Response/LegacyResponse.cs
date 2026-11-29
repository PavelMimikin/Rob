using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response;

public record LegacyResponse(string AuthToken)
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
	public virtual bool Equals(LegacyResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LegacyResponse(LegacyResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string AuthToken)
	{
		AuthToken = null;
	}
}
