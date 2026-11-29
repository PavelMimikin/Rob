using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.Global.Chat;

public abstract record ChatTab
{
	public record Channel(ChatChannelModel ChatChannel) : ChatTab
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

		public ChatChannelModel ChatChannel { get; set; }

		public override bool HasNewMessage()
		{
			return false;
		}

		public override bool IsHidden()
		{
			return false;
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
		public virtual bool Equals(Channel? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected Channel(Channel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out ChatChannelModel ChatChannel)
		{
			ChatChannel = null;
		}
	}

	public record PrivateList(PrivateChatChannelsModel PrivatesList) : ChatTab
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

		public PrivateChatChannelsModel PrivatesList { get; set; }

		public override bool HasNewMessage()
		{
			return false;
		}

		public override bool IsHidden()
		{
			return false;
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
		public virtual bool Equals(PrivateList? other)
		{
			return false;
		}

		[CompilerGenerated]
		protected PrivateList(PrivateList original)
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

	public abstract bool HasNewMessage();

	public abstract bool IsHidden();

	[CompilerGenerated]
	public override string ToString()
	{
		return null;
	}

	[CompilerGenerated]
	public virtual bool Equals(ChatTab? other)
	{
		return false;
	}
}
