using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Database), "database")]
public abstract record GetLinkError
{
	public sealed record Database(DatabaseMessage Message) : GetLinkError(null)
	{
		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		[JsonPropertyName("message")]
		[JsonRequired]
		public DatabaseMessage Message { get; set; }

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		protected override bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Database? other)
		{
			return false;
		}

		[CompilerGenerated]
		private Database(Database original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out DatabaseMessage Message)
		{
			Message = default;
		}
	}

	[JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
	public enum DatabaseMessage
	{
		[JsonStringEnumMemberName("user_not_found")]
		UserNotFound,
		[JsonStringEnumMemberName("pool")]
		Pool,
		[JsonStringEnumMemberName("other")]
		Other
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(GetLinkError? other)
	{
		return false;
	}
}
