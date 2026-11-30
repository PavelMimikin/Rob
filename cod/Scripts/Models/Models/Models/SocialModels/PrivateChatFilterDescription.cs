using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Models.SocialModels
{
	public class PrivateChatFilterDescription : EnumItem
	{
		private static readonly Enum<PrivateChatFilterDescription> _enum;

		[CompilerGenerated]
		private static readonly PrivateChatFilterDescription _003CAll_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PrivateChatFilterDescription _003CNone_003Ek__BackingField;

		public static ReadOnlyEnum<PrivateChatFilterDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PrivateChatFilterDescription All
		{
			[CompilerGenerated]
			get
			{
				return _003CAll_003Ek__BackingField;
			}
		}

		public static PrivateChatFilterDescription None
		{
			[CompilerGenerated]
			get
			{
				return _003CNone_003Ek__BackingField;
			}
		}

		private PrivateChatFilterDescription(string id)
			: base(null, 0)
		{
		}
	}
}
