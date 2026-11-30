using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses
{
	public class StoreInfoResponse : IEquatable<StoreInfoResponse>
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

		[JsonPropertyName("user")]
		[JsonRequired]
		public StoreUserInfo User { get; set; }

		[JsonPropertyName("transaction_tiers")]
		[JsonRequired]
		public string[] TransactionTiers { get; set; }

		public StoreInfoResponse(StoreUserInfo User, string[] TransactionTiers)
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
		public static bool operator !=(StoreInfoResponse left, StoreInfoResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(StoreInfoResponse left, StoreInfoResponse right)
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
		public virtual bool Equals(StoreInfoResponse other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StoreInfoResponse([System.Runtime.CompilerServices.Nullable(1)] StoreInfoResponse original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out StoreUserInfo User, out string[] TransactionTiers)
		{
			User = null;
			TransactionTiers = null;
		}
	}
}
