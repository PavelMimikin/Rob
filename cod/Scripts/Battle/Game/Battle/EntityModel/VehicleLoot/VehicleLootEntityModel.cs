using System.Runtime.CompilerServices;
using Game.Battle.Entities.VehicleLoot;
using Models.Models.VehicleLootModel;

namespace Game.Battle.EntityModel.VehicleLoot
{
	public class VehicleLootEntityModel : EntityModel
	{
		public readonly VehicleLootModel ServerModel;

		[CompilerGenerated]
		private readonly VehicleLootClientModel _003CClientModel_003Ek__BackingField;

		public VehicleLootClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public VehicleLootEntityModel(int id, VehicleLootModel serverModel)
			: base(0)
		{
		}
	}
}
