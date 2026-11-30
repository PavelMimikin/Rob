using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
	[JsonDerivedType(typeof(Database), "database")]
	[JsonDerivedType(typeof(Authorization), "authorization")]
	public abstract class LoginError : IEquatable<LoginError>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public sealed class Database : LoginError, IEquatable<Database>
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

			public Database(DatabaseMessage Message)
				: base(null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Database left, Database right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Database left, Database right)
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
			public sealed override bool Equals(LoginError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(Database other)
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
				Message = default(DatabaseMessage);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public sealed class Authorization : LoginError, IEquatable<Authorization>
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

			public Authorization(AuthorizationMessage Message)
				: base(null)
			{
			}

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

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(Authorization left, Authorization right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Authorization left, Authorization right)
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
			public sealed override bool Equals(LoginError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(Authorization other)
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
				Message = default(AuthorizationMessage);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		[JsonConverter(typeof(JsonStringEnumConverter<AuthorizationMessage>))]
		public enum AuthorizationMessage
		{
			[JsonStringEnumMemberName("validation_failed")]
			ValidationFailed = 0,
			[JsonStringEnumMemberName("remote_request_failed")]
			RemoteRequestFailed = 1
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		[JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
		public enum DatabaseMessage
		{
			[JsonStringEnumMemberName("pool")]
			Pool = 0,
			[JsonStringEnumMemberName("other")]
			Other = 1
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
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(LoginError left, LoginError right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LoginError left, LoginError right)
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
		public virtual bool Equals(LoginError other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LoginError(LoginError original)
		{
		}

		protected LoginError()
		{
		}
	}
}
