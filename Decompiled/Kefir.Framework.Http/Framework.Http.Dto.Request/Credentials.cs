using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request;

public record Credentials(string Jwt)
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

	[JsonPropertyName("jwt")]
	[JsonRequired]
	public string Jwt { get; set; }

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
	public virtual bool Equals(Credentials? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected Credentials(Credentials original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Jwt)
	{
		Jwt = null;
	}
}
