using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class TestReceipt : IEquatable<TestReceipt>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[JsonPropertyName("payment_id")]
		public string PaymentId { get; set; }

		[System.Runtime.CompilerServices.Nullable(1)]
		[JsonPropertyName("item_id")]
		[JsonRequired]
		[field: System.Runtime.CompilerServices.Nullable(1)]
		public string ItemId
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			get;
			[System.Runtime.CompilerServices.NullableContext(1)]
			set;
		}

		[JsonPropertyName("quantity")]
		[JsonRequired]
		public int Quantity { get; set; }

		[JsonPropertyName("purchase_time")]
		[JsonRequired]
		public long PurchaseTime { get; set; }

		[JsonPropertyName("price")]
		[JsonRequired]
		public double Price { get; set; }

		[System.Runtime.CompilerServices.Nullable(1)]
		[JsonPropertyName("currency")]
		[JsonRequired]
		[field: System.Runtime.CompilerServices.Nullable(1)]
		public string Currency
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			get;
			[System.Runtime.CompilerServices.NullableContext(1)]
			set;
		}

		[JsonPropertyName("order_id")]
		public string OrderId { get; set; }

		[JsonPropertyName("transaction_id")]
		public string TransactionId { get; set; }

		[JsonPropertyName("virtual_item_id")]
		public string VirtualItemId { get; set; }

		public TestReceipt(string PaymentId, [System.Runtime.CompilerServices.Nullable(1)] string ItemId, int Quantity, long PurchaseTime, double Price, [System.Runtime.CompilerServices.Nullable(1)] string Currency, string OrderId, string TransactionId, string VirtualItemId)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator !=(TestReceipt left, TestReceipt right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==(TestReceipt left, TestReceipt right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[CompilerGenerated]
		public virtual bool Equals(TestReceipt other)
		{
			return false;
		}

		[CompilerGenerated]
		protected TestReceipt([System.Runtime.CompilerServices.Nullable(1)] TestReceipt original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string PaymentId, [System.Runtime.CompilerServices.Nullable(1)] out string ItemId, out int Quantity, out long PurchaseTime, out double Price, [System.Runtime.CompilerServices.Nullable(1)] out string Currency, out string OrderId, out string TransactionId, out string VirtualItemId)
		{
			PaymentId = null;
			ItemId = null;
			Quantity = default(int);
			PurchaseTime = default(long);
			Price = default(double);
			Currency = null;
			OrderId = null;
			TransactionId = null;
			VirtualItemId = null;
		}
	}
}
