using System.Runtime.CompilerServices;
using Models.Models.FurnitureLoot;

namespace Game.Battle.EntityModel.FurnitureLoot
{
	public class FurnitureLootEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly FurnitureLootModel _003CServerModel_003Ek__BackingField;

		public FurnitureLootModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public FurnitureLootEntityModel(int id, FurnitureLootModel serverModel)
			: base(0)
		{
		}
	}
}
