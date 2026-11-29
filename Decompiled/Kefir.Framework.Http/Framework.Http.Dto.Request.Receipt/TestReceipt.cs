using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt;

public record TestReceipt(string? PaymentId, string ItemId, int Quantity, long PurchaseTime, double Price, string Currency, string? OrderId, string? TransactionId, string? VirtualItemId)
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

	[JsonPropertyName("payment_id")]
	public string? PaymentId { get; set; }

	[JsonPropertyName("item_id")]
	[JsonRequired]
	public string ItemId { get; set; }

	[JsonPropertyName("quantity")]
	[JsonRequired]
	public int Quantity { get; set; }

	[JsonPropertyName("purchase_time")]
	[JsonRequired]
	public long PurchaseTime { get; set; }

	[JsonPropertyName("price")]
	[JsonRequired]
	public double Price { get; set; }

	[JsonPropertyName("currency")]
	[JsonRequired]
	public string Currency { get; set; }

	[JsonPropertyName("order_id")]
	public string? OrderId { get; set; }

	[JsonPropertyName("transaction_id")]
	public string? TransactionId { get; set; }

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
	public virtual bool Equals(TestReceipt? other)
	{
		return false;
	}

	[CompilerGenerated]
	protected TestReceipt(TestReceipt original)
	{
	}

	[CompilerGenerated]
	public void Deconstruct(out string? PaymentId, out string ItemId, out int Quantity, out long PurchaseTime, out double Price, out string Currency, out string? OrderId, out string? TransactionId, out string? VirtualItemId)
	{
		PaymentId = null;
		ItemId = null;
		Quantity = default;
		PurchaseTime = default;
		Price = default;
		Currency = null;
		OrderId = null;
		TransactionId = null;
		VirtualItemId = null;
	}
}
