using Framework.Replication.Data.Primitive;
using Framework.Replication.Enum;
using Models.References.Cargo;

namespace Models.Data
{
	public class RandomCargoData : ReferenceData<CargoDescription>
	{
		public RandomCargoData()
			: base((IEnum<CargoDescription>)null)
		{
		}
	}
}
