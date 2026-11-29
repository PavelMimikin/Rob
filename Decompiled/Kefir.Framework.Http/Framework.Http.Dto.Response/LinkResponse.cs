using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response;

public record LinkResponse(string KefirId)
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

	[JsonPropertyName("kefir_id")]
	[JsonRequired]
	public string KefirId { get; set; }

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
	public virtual bool Equals(LinkResponse? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected LinkResponse(LinkResponse original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string KefirId)
	{
		KefirId = null;
	}
}
