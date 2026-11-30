using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class OpsTokenResponse : IEquatable<OpsTokenResponse>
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

		[JsonPropertyName("token")]
		[JsonRequired]
		public string Token { get; set; }

		public OpsTokenResponse(string Token)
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
		public static bool operator !=(OpsTokenResponse left, OpsTokenResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(OpsTokenResponse left, OpsTokenResponse right)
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
		public virtual bool Equals(OpsTokenResponse other)
		{
			return false;
		}

		[CompilerGenerated]
		protected OpsTokenResponse(OpsTokenResponse original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Token)
		{
			Token = null;
		}
	}
}
