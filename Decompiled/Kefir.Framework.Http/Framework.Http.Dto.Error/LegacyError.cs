using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(LegacyAuth), "legacy_auth")]
[JsonDerivedType(typeof(RepeatedMigration), "repeated_migration")]
public abstract record LegacyError
{
	public sealed record Database(DatabaseMessage Message) : LegacyError(null)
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

	public sealed record LegacyAuth(LegacyAuthMessage Message) : LegacyError(null)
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
		public LegacyAuthMessage Message { get; set; }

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
		public bool Equals(LegacyAuth? other)
		{
			return false;
		}

		[CompilerGenerated]
		private LegacyAuth(LegacyAuth original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out LegacyAuthMessage Message)
		{
			Message = default;
		}
	}

	public sealed record RepeatedMigration(MigratedAccount Account) : LegacyError(null)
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

		[JsonPropertyName("account")]
		[JsonRequired]
		public MigratedAccount Account { get; set; }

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
		public bool Equals(RepeatedMigration? other)
		{
			return false;
		}

		[CompilerGenerated]
		private RepeatedMigration(RepeatedMigration original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out MigratedAccount Account)
		{
			Account = default;
		}
	}

	[JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
	public enum DatabaseMessage
	{
		[JsonStringEnumMemberName("pool")]
		Pool,
		[JsonStringEnumMemberName("other")]
		Other
	}

	[JsonConverter(typeof(JsonStringEnumConverter<LegacyAuthMessage>))]
	public enum LegacyAuthMessage
	{
		[JsonStringEnumMemberName("invalid_token")]
		InvalidToken,
		[JsonStringEnumMemberName("disabled")]
		Disabled
	}

	[JsonConverter(typeof(JsonStringEnumConverter<MigratedAccount>))]
	public enum MigratedAccount
	{
		[JsonStringEnumMemberName("guest")]
		Guest,
		[JsonStringEnumMemberName("linked")]
		Linked,
		[JsonStringEnumMemberName("deactivated")]
		Deactivated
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
	public virtual bool Equals(LegacyError? other)
	{
		return false;
	}
}
