using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Requests
{
	public class CreateOrderRequest : IEquatable<CreateOrderRequest>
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

		[JsonPropertyName("uid")]
		[JsonRequired]
		public string Uid { get; set; }

		[JsonPropertyName("transaction_tier")]
		[JsonRequired]
		public string TransactionTier { get; set; }

		[JsonPropertyName("virtual_item_id")]
		[JsonRequired]
		public string VirtualItemId { get; set; }

		[JsonPropertyName("language")]
		[JsonRequired]
		public string Language { get; set; }

		[JsonPropertyName("currency")]
		public string Currency { get; set; }

		public CreateOrderRequest(string Uid, string TransactionTier, string VirtualItemId, string Language, string Currency)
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

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(CreateOrderRequest left, CreateOrderRequest right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(CreateOrderRequest left, CreateOrderRequest right)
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
		public virtual bool Equals(CreateOrderRequest other)
		{
			return false;
		}

		[CompilerGenerated]
		protected CreateOrderRequest([System.Runtime.CompilerServices.Nullable(1)] CreateOrderRequest original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Uid, out string TransactionTier, out string VirtualItemId, out string Language, out string Currency)
		{
			Uid = null;
			TransactionTier = null;
			VirtualItemId = null;
			Language = null;
			Currency = null;
		}
	}
}
