using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses
{
	public class StoreUserInfo : IEquatable<StoreUserInfo>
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

		[JsonPropertyName("state")]
		[JsonRequired]
		public string State { get; set; }

		[JsonPropertyName("country")]
		[JsonRequired]
		public string Country { get; set; }

		[JsonPropertyName("currency")]
		[JsonRequired]
		public string Currency { get; set; }

		[JsonPropertyName("status")]
		[JsonRequired]
		public string Status { get; set; }

		public StoreUserInfo(string State, string Country, string Currency, string Status)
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
		public static bool operator !=(StoreUserInfo left, StoreUserInfo right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(StoreUserInfo left, StoreUserInfo right)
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
		public virtual bool Equals(StoreUserInfo other)
		{
			return false;
		}

		[CompilerGenerated]
		protected StoreUserInfo([System.Runtime.CompilerServices.Nullable(1)] StoreUserInfo original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string State, out string Country, out string Currency, out string Status)
		{
			State = null;
			Country = null;
			Currency = null;
			Status = null;
		}
	}
}
