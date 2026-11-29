using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Authorization), "authorization")]
public abstract record LinkError
{
	public sealed record Database(DatabaseMessage Message) : LinkError(null)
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

	public sealed record Authorization(AuthorizationMessage Message) : LinkError(null)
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
		public AuthorizationMessage Message { get; set; }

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
		public bool Equals(Authorization? other)
		{
			return false;
		}

		[CompilerGenerated]
		private Authorization(Authorization original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out AuthorizationMessage Message)
		{
			Message = default;
		}
	}

	[JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
	public enum DatabaseMessage
	{
		[JsonStringEnumMemberName("user_not_found")]
		UserNotFound,
		[JsonStringEnumMemberName("conflict")]
		Conflict,
		[JsonStringEnumMemberName("pool")]
		Pool,
		[JsonStringEnumMemberName("other")]
		Other
	}

	[JsonConverter(typeof(JsonStringEnumConverter<AuthorizationMessage>))]
	public enum AuthorizationMessage
	{
		[JsonStringEnumMemberName("validation_failed")]
		ValidationFailed,
		[JsonStringEnumMemberName("remote_request_failed")]
		RemoteRequestFailed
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
	public virtual bool Equals(LinkError? other)
	{
		return false;
	}
}
