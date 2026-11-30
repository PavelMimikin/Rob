using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.Chat
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public abstract class ChatTab : IEquatable<ChatTab>
	{
		[System.Runtime.CompilerServices.NullableContext(0)]
		public class Channel : ChatTab, IEquatable<Channel>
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

			public ChatChannelModel ChatChannel { get; set; }

			public Channel(ChatChannelModel ChatChannel)
			{
			}

			public override bool HasNewMessage()
			{
				return false;
			}

			public override bool IsHidden()
			{
				return false;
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
			public static bool operator !=(Channel left, Channel right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(Channel left, Channel right)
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
			public sealed override bool Equals(ChatTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(Channel other)
			{
				return false;
			}

			[CompilerGenerated]
			protected Channel([System.Runtime.CompilerServices.Nullable(1)] Channel original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out ChatChannelModel ChatChannel)
			{
				ChatChannel = null;
			}
		}

		[System.Runtime.CompilerServices.NullableContext(0)]
		public class PrivateList : ChatTab, IEquatable<PrivateList>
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

			public PrivateChatChannelsModel PrivatesList { get; set; }

			public PrivateList(PrivateChatChannelsModel PrivatesList)
			{
			}

			public override bool HasNewMessage()
			{
				return false;
			}

			public override bool IsHidden()
			{
				return false;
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
			public static bool operator !=(PrivateList left, PrivateList right)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public static bool operator ==(PrivateList left, PrivateList right)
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
			public sealed override bool Equals(ChatTab other)
			{
				return false;
			}

			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			public virtual bool Equals(PrivateList other)
			{
				return false;
			}

			[CompilerGenerated]
			protected PrivateList([System.Runtime.CompilerServices.Nullable(1)] PrivateList original)
			{
			}

			[CompilerGenerated]
			public void Deconstruct(out PrivateChatChannelsModel PrivatesList)
			{
				PrivatesList = null;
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

		protected ChatTab()
		{
		}

		public abstract bool HasNewMessage();

		public abstract bool IsHidden();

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
		public static bool operator !=(ChatTab left, ChatTab right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(ChatTab left, ChatTab right)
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
		public virtual bool Equals(ChatTab other)
		{
			return false;
		}

		[CompilerGenerated]
		protected ChatTab(ChatTab original)
		{
		}
	}
}
