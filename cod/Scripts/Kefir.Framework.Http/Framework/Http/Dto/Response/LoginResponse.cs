using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Response
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class LoginResponse : IEquatable<LoginResponse>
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

		[JsonPropertyName("auth_token")]
		[JsonRequired]
		public string AuthToken { get; set; }

		[JsonPropertyName("new_user")]
		[JsonRequired]
		public bool NewUser { get; set; }

		public LoginResponse(string AuthToken, bool NewUser)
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
		public static bool operator !=(LoginResponse left, LoginResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LoginResponse left, LoginResponse right)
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
		public virtual bool Equals(LoginResponse other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LoginResponse(LoginResponse original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string AuthToken, out bool NewUser)
		{
			AuthToken = null;
			NewUser = default(bool);
		}
	}
}
