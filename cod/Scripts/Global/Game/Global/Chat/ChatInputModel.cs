using System;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.Core.Now;
using Framework.Ecs.Message;
using Models.Models.ExpiringResource;
using Network.Connection;
using UI;

namespace Game.Global.Chat
{
	public abstract class ChatInputModel : IEquatable<ChatInputModel>
	{
		public class NoInput : ChatInputModel, IEquatable<NoInput>
		{
			public enum NoInputReason
			{
				Unavailable = 0,
				Readonly = 1,
				Cooldown = 2,
				Restricted = 3
			}

			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public NoInputReason Reason { get; set; }

			public IText Warning { get; set; }

			public long CooldownEndTs { get; set; }

			public NoInput(NoInputReason Reason, IText Warning = null, long CooldownEndTs = 0L)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(NoInput left, NoInput right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(NoInput left, NoInput right)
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
			public sealed override bool Equals(ChatInputModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(NoInput other)
			{
				return false;
			}

			[CompilerGenerated]
			protected NoInput([System.Runtime.CompilerServices.Nullable(1)] NoInput original)
				: base(null)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out NoInputReason Reason, out IText Warning, out long CooldownEndTs)
			{
				Reason = default(NoInputReason);
				Warning = null;
				CooldownEndTs = default(long);
			}
		}

		public class RestrictedInput : NoInput, IEquatable<RestrictedInput>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
				[CompilerGenerated]
				get
				{
					return null;
				}
			}

			public RoomInput Input { get; set; }

			public override IRoomConnection ReportRoom
			{
				get
				{
					return null;
				}
			}

			public RestrictedInput(RoomInput Input)
				: base(NoInputReason.Unavailable, null, 0L)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RestrictedInput left, RestrictedInput right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RestrictedInput left, RestrictedInput right)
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
			public sealed override bool Equals(NoInput other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RestrictedInput other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RestrictedInput([System.Runtime.CompilerServices.Nullable(1)] RestrictedInput original)
				: base(NoInputReason.Unavailable, null, 0L)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out RoomInput Input)
			{
				Input = null;
			}
		}

		public class RoomInput : ChatInputModel, IEquatable<RoomInput>
		{
			[System.Runtime.CompilerServices.Nullable(1)]
			[CompilerGenerated]
			protected override Type EqualityContract
			{
				[System.Runtime.CompilerServices.NullableContext(1)]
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

			public override bool IsInteractable
			{
				get
				{
					return false;
				}
			}

			public override IRoomConnection ReportRoom
			{
				get
				{
					return null;
				}
			}

			public RoomInput(IRoomConnection Room, ExpiringResourceModel Cooldown, INow Now, Func<string, IMessage> BuildMessage)
				: base(null)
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
			protected override bool PrintMembers(StringBuilder builder)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator !=(RoomInput left, RoomInput right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(RoomInput left, RoomInput right)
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
			public sealed override bool Equals(ChatInputModel other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(RoomInput other)
			{
				return false;
			}

			[CompilerGenerated]
			protected RoomInput([System.Runtime.CompilerServices.Nullable(1)] RoomInput original)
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

		[System.Runtime.CompilerServices.NullableContext(1)]
		[System.Runtime.CompilerServices.Nullable(0)]
		public class PrivateRoomInput : RoomInput, IEquatable<PrivateRoomInput>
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

			[System.Runtime.CompilerServices.NullableContext(0)]
			public PrivateRoomInput(IRoomConnection Room, ExpiringResourceModel Cooldown, INow Now, Func<string, IMessage> BuildMessage)
				: base(null, null, null, null)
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
			public static bool operator !=(PrivateRoomInput left, PrivateRoomInput right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PrivateRoomInput left, PrivateRoomInput right)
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
			public sealed override bool Equals(RoomInput other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PrivateRoomInput other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PrivateRoomInput(PrivateRoomInput original)
				: base(null, null, null, null)
			{
			}

			[System.Runtime.CompilerServices.NullableContext(0)]
			[CompilerGenerated]
			public new void Deconstruct(out IRoomConnection Room, out ExpiringResourceModel Cooldown, out INow Now, out Func<string, IMessage> BuildMessage)
			{
				Room = null;
				Cooldown = null;
				Now = null;
				BuildMessage = null;
			}
		}

		public static readonly NoInput InputUnavailable;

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

		public virtual bool IsInteractable
		{
			get
			{
				return false;
			}
		}

		public virtual IRoomConnection ReportRoom
		{
			get
			{
				return null;
			}
		}

		public int CharactersLimit
		{
			get
			{
				return 0;
			}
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
		public static bool operator !=(ChatInputModel left, ChatInputModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ChatInputModel left, ChatInputModel right)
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
		public virtual bool Equals(ChatInputModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ChatInputModel([System.Runtime.CompilerServices.Nullable(1)] ChatInputModel original)
		{
		}

		protected ChatInputModel()
		{
		}
	}
}
