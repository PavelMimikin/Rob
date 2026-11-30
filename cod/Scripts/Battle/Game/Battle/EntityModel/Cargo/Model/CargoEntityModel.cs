using System.Runtime.CompilerServices;
using Models.Models.Cargo;

namespace Game.Battle.EntityModel.Cargo.Model
{
	public class CargoEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly CargoModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoClientModel _003CClientModel_003Ek__BackingField;

		public CargoModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public CargoClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public CargoEntityModel(int id, CargoModel serverModel)
			: base(0)
		{
		}
	}
}
