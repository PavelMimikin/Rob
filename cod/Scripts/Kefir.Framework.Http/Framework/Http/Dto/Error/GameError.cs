using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
	[JsonDerivedType(typeof(GameServer), "game_server")]
	[JsonDerivedType(typeof(Database), "database")]
	[JsonDerivedType(typeof(Deactivated), "deactivated")]
	public abstract class GameError : IEquatable<GameError>
	{
		[System.Runtime.CompilerServices.Nullable(0)]
		public sealed class GameServer : GameError, IEquatable<GameServer>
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

			public GameServer(GameServerMessage Message)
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
			public static bool operator !=(GameServer left, GameServer right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(GameServer left, GameServer right)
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
			public sealed override bool Equals(GameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(GameServer other)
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
				Message = default(GameServerMessage);
			}
		}

		[System.Runtime.CompilerServices.Nullable(0)]
		public sealed class Database : GameError, IEquatable<Database>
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
			public sealed override bool Equals(GameError other)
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
		public sealed class Deactivated : GameError, IEquatable<Deactivated>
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

			public Deactivated(int Reason)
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
			public static bool operator !=(Deactivated left, Deactivated right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Deactivated left, Deactivated right)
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
			public sealed override bool Equals(GameError other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public bool Equals(Deactivated other)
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
				Reason = default(int);
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		[JsonConverter(typeof(JsonStringEnumConverter<GameServerMessage>))]
		public enum GameServerMessage
		{
			[JsonStringEnumMemberName("authorization_failed")]
			AuthorizationFailed = 0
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
		public static bool operator !=(GameError left, GameError right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(GameError left, GameError right)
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
		public virtual bool Equals(GameError other)
		{
			return false;
		}

		[CompilerGenerated]
		protected GameError(GameError original)
		{
		}

		protected GameError()
		{
		}
	}
}
