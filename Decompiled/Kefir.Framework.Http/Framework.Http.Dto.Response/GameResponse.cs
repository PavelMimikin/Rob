using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response;

public record GameResponse(string Uid, string Token, string Host, ushort Port)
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

	[JsonPropertyName("token")]
	[JsonRequired]
	public string Token { get; set; }

	[JsonPropertyName("host")]
	[JsonRequired]
	public string Host { get; set; }

	[JsonPropertyName("port")]
	[JsonRequired]
	public ushort Port { get; set; }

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
	public virtual bool Equals(GameResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected GameResponse(GameResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uid, out string Token, out string Host, out ushort Port)
	{
		Uid = null;
		Token = null;
		Host = null;
		Port = default;
	}
}
