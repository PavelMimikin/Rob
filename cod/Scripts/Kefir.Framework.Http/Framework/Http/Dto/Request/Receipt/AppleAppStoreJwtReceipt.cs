using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class AppleAppStoreJwtReceipt : IEquatable<AppleAppStoreJwtReceipt>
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

		[JsonPropertyName("payload")]
		[JsonRequired]
		public string Payload { get; set; }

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

		public AppleAppStoreJwtReceipt(string Payload, [System.Runtime.CompilerServices.Nullable(2)] string VirtualItemId)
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
		public static bool operator !=(AppleAppStoreJwtReceipt left, AppleAppStoreJwtReceipt right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(AppleAppStoreJwtReceipt left, AppleAppStoreJwtReceipt right)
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
		public virtual bool Equals(AppleAppStoreJwtReceipt other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AppleAppStoreJwtReceipt(AppleAppStoreJwtReceipt original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Payload, [System.Runtime.CompilerServices.Nullable(2)] out string VirtualItemId)
		{
			Payload = null;
			VirtualItemId = null;
		}
	}
}
