using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Request.Receipt
{
	[System.Runtime.CompilerServices.NullableContext(2)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class SteamReceipt : IEquatable<SteamReceipt>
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

		[JsonPropertyName("item_id")]
		[JsonRequired]
		public uint ItemId { get; set; }

		[JsonPropertyName("order_id")]
		[JsonRequired]
		public ulong OrderId { get; set; }

		[JsonPropertyName("transaction_id")]
		[JsonRequired]
		public ulong TransactionId { get; set; }

		[JsonPropertyName("virtual_item_id")]
		public string VirtualItemId { get; set; }

		public SteamReceipt(uint ItemId, ulong OrderId, ulong TransactionId, string VirtualItemId)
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
		public static bool operator !=(SteamReceipt left, SteamReceipt right)
		{
			return false;
		}

		[CompilerGenerated]
		public static bool operator ==(SteamReceipt left, SteamReceipt right)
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
		public virtual bool Equals(SteamReceipt other)
		{
			return false;
		}

		[CompilerGenerated]
		protected SteamReceipt([System.Runtime.CompilerServices.Nullable(1)] SteamReceipt original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out uint ItemId, out ulong OrderId, out ulong TransactionId, out string VirtualItemId)
		{
			ItemId = default(uint);
			OrderId = default(ulong);
			TransactionId = default(ulong);
			VirtualItemId = null;
		}
	}
}
