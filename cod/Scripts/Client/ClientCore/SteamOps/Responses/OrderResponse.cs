using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class OrderResponse : IEquatable<OrderResponse>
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

		[JsonPropertyName("order_id")]
		[JsonRequired]
		public long OrderId { get; set; }

		[JsonPropertyName("transaction_id")]
		[JsonRequired]
		public long TransactionId { get; set; }

		public OrderResponse(long OrderId, long TransactionId)
		{
		}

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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(OrderResponse left, OrderResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(OrderResponse left, OrderResponse right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(OrderResponse other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OrderResponse(OrderResponse original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out long OrderId, out long TransactionId)
		{
			OrderId = default(long);
			TransactionId = default(long);
		}
	}
}
