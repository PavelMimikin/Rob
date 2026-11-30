using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.LootObjectModel.Random;

namespace Game.Battle.Entities.Building.Models
{
	public class RandomLootEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly RandomLootObjectModel _003CServerModel_003Ek__BackingField;

		public RandomLootObjectModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public RandomLootEntityModel(RandomLootObjectModel serverModel)
			: base(0)
		{
		}
	}
}
