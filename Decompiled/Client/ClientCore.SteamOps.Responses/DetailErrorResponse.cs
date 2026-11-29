using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses;

public record DetailErrorResponse(string Message, string Slug)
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

	[JsonPropertyName("message")]
	public string Message { get; set; }

	[JsonPropertyName("slug")]
	public string Slug { get; set; }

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
	public virtual bool Equals(DetailErrorResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected DetailErrorResponse(DetailErrorResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Message, out string Slug)
	{
		Message = null;
		Slug = null;
	}
}
