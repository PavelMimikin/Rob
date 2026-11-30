using System.Runtime.CompilerServices;
using Models.Models.PlotLoot;

namespace Game.Battle.EntityModel.PlotLoot.Models
{
	public class PlotLootEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PlotLootModel _003CServerModel_003Ek__BackingField;

		public PlotLootModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public PlotLootEntityModel(int id, PlotLootModel serverModel)
			: base(0)
		{
		}
	}
}
