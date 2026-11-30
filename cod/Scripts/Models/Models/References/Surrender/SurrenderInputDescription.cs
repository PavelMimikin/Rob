using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Surrender
{
	public class SurrenderInputDescription : EnumItem
	{
		private static readonly Enum<SurrenderInputDescription> _enum;

		[CompilerGenerated]
		private static readonly SurrenderInputDescription _003CStart_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SurrenderInputDescription _003CStop_003Ek__BackingField;

		public static ReadOnlyEnum<SurrenderInputDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SurrenderInputDescription Start
		{
			[CompilerGenerated]
			get
			{
				return _003CStart_003Ek__BackingField;
			}
		}

		public static SurrenderInputDescription Stop
		{
			[CompilerGenerated]
			get
			{
				return _003CStop_003Ek__BackingField;
			}
		}

		private SurrenderInputDescription(string id)
			: base(null, 0)
		{
		}
	}
}
