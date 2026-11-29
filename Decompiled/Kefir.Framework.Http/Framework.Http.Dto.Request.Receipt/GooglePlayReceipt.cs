using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt;

public record GooglePlayReceipt(string Json, string Signature, double Price, string Currency, string? VirtualItemId)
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

	[JsonPropertyName("json")]
	[JsonRequired]
	public string Json { get; set; }

	[JsonPropertyName("signature")]
	[JsonRequired]
	public string Signature { get; set; }

	[JsonPropertyName("price")]
	[JsonRequired]
	public double Price { get; set; }

	[JsonPropertyName("currency")]
	[JsonRequired]
	public string Currency { get; set; }

	[JsonPropertyName("virtual_item_id")]
	public string? VirtualItemId { get; set; }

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
	public virtual bool Equals(GooglePlayReceipt? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected GooglePlayReceipt(GooglePlayReceipt original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string Json, out string Signature, out double Price, out string Currency, out string? VirtualItemId)
	{
		Json = null;
		Signature = null;
		Price = default;
		Currency = null;
		VirtualItemId = null;
	}
}
