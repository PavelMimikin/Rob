using System.Runtime.CompilerServices;
using Models.Utils.Data.Option;

namespace Models.Data.Options
{
	public class RoomDataOption : Option
	{
		private static readonly global::Models.Utils.Data.Option.Options _options;

		[CompilerGenerated]
		private static readonly RoomDataOption _003CDatabase_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RoomDataOption _003CClient_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly RoomDataOption _003CAny_003Ek__BackingField;

		public static RoomDataOption Database
		{
			[CompilerGenerated]
			get
			{
				return _003CDatabase_003Ek__BackingField;
			}
		}

		public static RoomDataOption Client
		{
			[CompilerGenerated]
			get
			{
				return _003CClient_003Ek__BackingField;
			}
		}

		public static RoomDataOption Any
		{
			[CompilerGenerated]
			get
			{
				return _003CAny_003Ek__BackingField;
			}
		}

		private RoomDataOption(byte value)
			: base(0)
		{
		}
	}
}
