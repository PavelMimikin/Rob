using System.Runtime.CompilerServices;
using Models.Models.LootModel;

namespace Game.Battle.EntityModel.Loot
{
	public class LootEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly ILootModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootClientModel _003CClientModel_003Ek__BackingField;

		public ILootModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public LootClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public LootEntityModel(int id, ILootModel serverModel)
			: base(0)
		{
		}
	}
}
