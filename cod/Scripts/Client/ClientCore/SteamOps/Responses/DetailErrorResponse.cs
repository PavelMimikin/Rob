using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace ClientCore.SteamOps.Responses
{
	public class DetailErrorResponse : IEquatable<DetailErrorResponse>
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

		[JsonPropertyName("message")]
		public string Message { get; set; }

		[JsonPropertyName("slug")]
		public string Slug { get; set; }

		public DetailErrorResponse(string Message, string Slug)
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
		public static bool operator !=(DetailErrorResponse left, DetailErrorResponse right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(DetailErrorResponse left, DetailErrorResponse right)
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
		public virtual bool Equals(DetailErrorResponse other)
		{
			return false;
		}

		[CompilerGenerated]
		protected DetailErrorResponse([System.Runtime.CompilerServices.Nullable(1)] DetailErrorResponse original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out string Message, out string Slug)
		{
			Message = null;
			Slug = null;
		}
	}
}
