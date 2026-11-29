using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Database), "database")]
[JsonDerivedType(typeof(Receipt), "receipt")]
[JsonDerivedType(typeof(GameServer), "game_server")]
public abstract record ReceiptError
{
	public sealed record Database(DatabaseMessage Message) : ReceiptError(null)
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

	public sealed record Receipt(ReceiptMessage Message) : ReceiptError(null)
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
		public ReceiptMessage Message { get; set; }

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
		public bool Equals(Receipt? other)
		{
			return false;
		}

		[CompilerGenerated]
		private Receipt(Receipt original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ReceiptMessage Message)
		{
			Message = default;
		}
	}

	public sealed record GameServer(GameServerMessage Message) : ReceiptError(null)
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

	[JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
	public enum DatabaseMessage
	{
		[JsonStringEnumMemberName("conflict")]
		Conflict,
		[JsonStringEnumMemberName("user_not_found")]
		UserNotFound,
		[JsonStringEnumMemberName("pool")]
		Pool,
		[JsonStringEnumMemberName("other")]
		Other
	}

	[JsonConverter(typeof(JsonStringEnumConverter<ReceiptMessage>))]
	public enum ReceiptMessage
	{
		[JsonStringEnumMemberName("provider_disabled")]
		ProviderDisabled,
		[JsonStringEnumMemberName("validation_failed")]
		ValidationFailed,
		[JsonStringEnumMemberName("remote_request_failed")]
		RemoteRequestFailed
	}

	[JsonConverter(typeof(JsonStringEnumConverter<GameServerMessage>))]
	public enum GameServerMessage
	{
		[JsonStringEnumMemberName("payment_failed")]
		PaymentFailed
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
	public virtual bool Equals(ReceiptError? other)
	{
		return false;
	}
}
