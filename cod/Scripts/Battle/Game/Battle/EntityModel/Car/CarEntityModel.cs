using System.Runtime.CompilerServices;
using Models.Models.Car;

namespace Game.Battle.EntityModel.Car
{
	public class CarEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly CarModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CarClientModel _003CClientModel_003Ek__BackingField;

		public CarModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public CarClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public CarEntityModel(int id, CarModel serverModel)
			: base(0)
		{
		}
	}
}
