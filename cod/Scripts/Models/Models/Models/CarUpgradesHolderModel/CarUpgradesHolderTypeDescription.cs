using Framework.Replication.Enum;
using Models.Utils.EnumItem;

namespace Models.Models.CarUpgradesHolderModel
{
	public class CarUpgradesHolderTypeDescription : MyEnumItem
	{
		private static readonly Enum<CarUpgradesHolderTypeDescription> _enum;

		public static readonly CarUpgradesHolderTypeDescription Hood;

		public static readonly CarUpgradesHolderTypeDescription Undercarriage;

		public static readonly CarUpgradesHolderTypeDescription Trunk;

		public static ReadOnlyEnum<CarUpgradesHolderTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private CarUpgradesHolderTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
