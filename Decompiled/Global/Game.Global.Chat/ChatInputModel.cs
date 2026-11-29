using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Now;
using Framework.Ecs.Message;
using Models.Models.ExpiringResource;
using Network.Connection;
using UI;

namespace Game.Global.Chat;

public abstract record ChatInputModel
{
	public record NoInput(NoInput.NoInputReason Reason, IText Warning = null, long CooldownEndTs = 0L) : ChatInputModel(null)
	{
		public enum NoInputReason
		{
			Unavailable,
			Readonly,
			Cooldown,
			Restricted
		}

		[CompilerGenerated]
		protected override Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public NoInputReason Reason { get; set; }

		public IText Warning { get; set; }

		public long CooldownEndTs { get; set; }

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
		public virtual bool Equals(NoInput? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected NoInput(NoInput original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out NoInputReason Reason, out IText Warning, out long CooldownEndTs)
		{
			Reason = default;
			Warning = null;
			CooldownEndTs = default;
		}
	}

	public record RestrictedInput(RoomInput Input) : NoInput(NoInputReason.Unavailable, null, 0L)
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

		public RoomInput Input { get; set; }

		public override IRoomConnection ReportRoom => null;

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
		public virtual bool Equals(RestrictedInput? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RestrictedInput(RestrictedInput original)
			: base(NoInputReason.Unavailable, null, 0L)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out RoomInput Input)
		{
			Input = null;
		}
	}

	public record RoomInput(IRoomConnection Room, ExpiringResourceModel Cooldown, INow Now, Func<string, IMessage> BuildMessage) : ChatInputModel(null)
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

		public IRoomConnection Room { get; set; }

		public ExpiringResourceModel Cooldown { get; set; }

		public INow Now { get; set; }

		public Func<string, IMessage> BuildMessage { get; set; }

		public override bool IsInteractable => false;

		public override IRoomConnection ReportRoom => null;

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
		public virtual bool Equals(RoomInput? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RoomInput(RoomInput original)
			: base(null)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IRoomConnection Room, out ExpiringResourceModel Cooldown, out INow Now, out Func<string, IMessage> BuildMessage)
		{
			Room = null;
			Cooldown = null;
			Now = null;
			BuildMessage = null;
		}
	}

	public record PrivateRoomInput(IRoomConnection Room, ExpiringResourceModel Cooldown, INow Now, Func<string, IMessage> BuildMessage) : RoomInput(null, null, null, null)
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
		public virtual bool Equals(PrivateRoomInput? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PrivateRoomInput(PrivateRoomInput original)
			: base(null, null, null, null)
		{
		}

		[CompilerGenerated]
		public new void Deconstruct(out IRoomConnection Room, out ExpiringResourceModel Cooldown, out INow Now, out Func<string, IMessage> BuildMessage)
		{
			Room = null;
			Cooldown = null;
			Now = null;
			BuildMessage = null;
		}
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

	public virtual bool IsInteractable => false;

	public virtual IRoomConnection ReportRoom => null;

	public int CharactersLimit => 0;

	public static readonly NoInput InputUnavailable;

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

	[CompilerGenerated]
	public virtual bool Equals(ChatInputModel? other)
	{
		return false;
	}
}
