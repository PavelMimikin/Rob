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
	public abstract class GetLinkError : IEquatable<GetLinkError>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public sealed class Database : GetLinkError, IEquatable<Database>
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
			public sealed override bool Equals(GetLinkError other)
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

		[System.Runtime.CompilerServices.NullableContext(0)]
		[JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
		public enum DatabaseMessage
		{
			[JsonStringEnumMemberName("user_not_found")]
			UserNotFound = 0,
			[JsonStringEnumMemberName("pool")]
			Pool = 1,
			[JsonStringEnumMemberName("other")]
			Other = 2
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
		public static bool operator !=(GetLinkError left, GetLinkError right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(GetLinkError left, GetLinkError right)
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
		public virtual bool Equals(GetLinkError other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GetLinkError(GetLinkError original)
		{
		}

		protected GetLinkError()
		{
		}
	}
}
