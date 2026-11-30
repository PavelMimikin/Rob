using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.LocationDefenseBlock
{
	public class LocationDefenseBlockEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly DefenseBlockPublicModel _003CServerModel_003Ek__BackingField;

		public DefenseBlockPublicModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public LocationDefenseBlockEntityModel(int id, DefenseBlockPublicModel serverModel)
			: base(0)
		{
		}
	}
}
