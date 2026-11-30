using System.Runtime.CompilerServices;

namespace Game.Global.Chat
{
	public class ChatSourceSettings
	{
		[CompilerGenerated]
		private readonly ChatMessageComposition _003CComposition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ChatMessageType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPrivate_003Ek__BackingField;

		public ChatMessageComposition Composition
		{
			[CompilerGenerated]
			get
			{
				return _003CComposition_003Ek__BackingField;
			}
		}

		public ChatMessageType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public bool IsPrivate
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPrivate_003Ek__BackingField;
			}
		}

		public ChatSourceSettings(ChatMessageComposition composition, ChatMessageType type, bool isPrivate)
		{
		}

		public bool HasFlag(ChatMessageComposition composition)
		{
			return false;
		}
	}
}
