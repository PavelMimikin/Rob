using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.LootNode;

namespace Game.Battle.Entities.Building
{
	public class LootNodeEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly LootNodeModel _003CServerModel_003Ek__BackingField;

		public LootNodeModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public LootNodeEntityModel(LootNodeModel serverModel)
			: base(0)
		{
		}
	}
}
