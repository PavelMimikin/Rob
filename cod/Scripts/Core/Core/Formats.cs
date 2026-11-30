using System.Runtime.CompilerServices;
using Framework.Value.Format;

namespace Core
{
	public static class Formats
	{
		[CompilerGenerated]
		private static readonly IFormat _003CMessagePack_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly IFormat _003CJson_003Ek__BackingField;

		public static IFormat MessagePack
		{
			[CompilerGenerated]
			get
			{
				return _003CMessagePack_003Ek__BackingField;
			}
		}

		public static IFormat Json
		{
			[CompilerGenerated]
			get
			{
				return _003CJson_003Ek__BackingField;
			}
		}
	}
}
