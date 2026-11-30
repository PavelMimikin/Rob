using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class PlotHelicopterSlotDescription : EnumItem
	{
		private static readonly Enum<PlotHelicopterSlotDescription> _enum;

		[CompilerGenerated]
		private static readonly PlotHelicopterSlotDescription _003CSlot0_003Ek__BackingField;

		public static ReadOnlyEnum<PlotHelicopterSlotDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PlotHelicopterSlotDescription Slot0
		{
			[CompilerGenerated]
			get
			{
				return _003CSlot0_003Ek__BackingField;
			}
		}

		private PlotHelicopterSlotDescription(string id)
			: base(null, 0)
		{
		}
	}
}
