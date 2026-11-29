using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response;

public record GuestResponse(string AuthToken, bool NewUser)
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

	[JsonPropertyName("new_user")]
	[JsonRequired]
	public bool NewUser { get; set; }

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
	public virtual bool Equals(GuestResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected GuestResponse(GuestResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string AuthToken, out bool NewUser)
	{
		AuthToken = null;
		NewUser = default;
	}
}
