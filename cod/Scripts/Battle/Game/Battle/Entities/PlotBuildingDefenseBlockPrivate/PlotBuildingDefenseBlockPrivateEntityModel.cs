using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.PlotBuildingDefenseBlockPrivate
{
	public class PlotBuildingDefenseBlockPrivateEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly DefenseBlockPrivateModel _003CServerModel_003Ek__BackingField;

		public DefenseBlockPrivateModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public PlotBuildingDefenseBlockPrivateEntityModel(int id, DefenseBlockPrivateModel serverModel)
			: base(0)
		{
		}
	}
}
