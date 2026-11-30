using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Damage
{
	public class DamageTypeDescription : EnumItem
	{
		private static readonly Enum<DamageTypeDescription> _enum;

		public static DamageTypeDescription Gas;

		public static ReadOnlyEnum<DamageTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private DamageTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
