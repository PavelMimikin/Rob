using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.LootObjectModel.Static;

namespace Game.Battle.Entities.Building.Models
{
	public class StaticLootEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly StaticLootObjectModel _003CServerModel_003Ek__BackingField;

		public StaticLootObjectModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public StaticLootEntityModel(StaticLootObjectModel serverModel)
			: base(0)
		{
		}
	}
}
