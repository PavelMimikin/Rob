using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(GameServer), "game_server")]
[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Deactivated), "deactivated")]
public abstract record GameError
{
	public sealed record GameServer(GameServerMessage Message) : GameError(null)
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
		public GameServerMessage Message { get; set; }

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
		public bool Equals(GameServer? other)
		{
			return false;
		}

		[CompilerGenerated]
		private GameServer(GameServer original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out GameServerMessage Message)
		{
			Message = default;
		}
	}

	public sealed record Database(DatabaseMessage Message) : GameError(null)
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

	public sealed record Deactivated(int Reason) : GameError(null)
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

		[JsonPropertyName("reason")]
		[JsonRequired]
		public int Reason { get; set; }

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
		public bool Equals(Deactivated? other)
		{
			return false;
		}

		[CompilerGenerated]
		private Deactivated(Deactivated original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int Reason)
		{
			Reason = default;
		}
	}

	[JsonConverter(typeof(JsonStringEnumConverter<GameServerMessage>))]
	public enum GameServerMessage
	{
		[JsonStringEnumMemberName("authorization_failed")]
		AuthorizationFailed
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
	public virtual bool Equals(GameError? other)
	{
		return false;
	}
}
