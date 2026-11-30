using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.Ghl
{
	public class GameResponse : IEquatable<GameResponse>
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

		[JsonPropertyName("token")]
		[JsonRequired]
		public string Token { get; set; }

		[JsonPropertyName("host")]
		[JsonRequired]
		public string Host { get; set; }

		[JsonPropertyName("port")]
		[JsonRequired]
		public ushort Port { get; set; }

		public GameResponse(string Uid, string Token, string Host, ushort Port)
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
		public static bool operator !=(GameResponse left, GameResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(GameResponse left, GameResponse right)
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
		public virtual bool Equals(GameResponse other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GameResponse([System.Runtime.CompilerServices.Nullable(1)] GameResponse original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Uid, out string Token, out string Host, out ushort Port)
		{
			Uid = null;
			Token = null;
			Host = null;
			Port = default(ushort);
		}
	}
}
