using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class GooglePlayReceipt : IEquatable<GooglePlayReceipt>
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

		[System.Runtime.CompilerServices.Nullable(2)]
		[JsonPropertyName("virtual_item_id")]
		[field: System.Runtime.CompilerServices.Nullable(2)]
		public string VirtualItemId
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			get;
			[System.Runtime.CompilerServices.NullableContext(2)]
			set;
		}

		public GooglePlayReceipt(string Json, string Signature, double Price, string Currency, [System.Runtime.CompilerServices.Nullable(2)] string VirtualItemId)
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
		public static bool operator !=(GooglePlayReceipt left, GooglePlayReceipt right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(GooglePlayReceipt left, GooglePlayReceipt right)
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
		public virtual bool Equals(GooglePlayReceipt other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GooglePlayReceipt(GooglePlayReceipt original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Json, out string Signature, out double Price, out string Currency, [System.Runtime.CompilerServices.Nullable(2)] out string VirtualItemId)
		{
			Json = null;
			Signature = null;
			Price = default(double);
			Currency = null;
			VirtualItemId = null;
		}
	}
}
