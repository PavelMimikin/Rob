using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Models.Models.HoldingCell;

namespace Game.Battle.Entities.HoldingCell.Models
{
	public class HoldingCellEntityModel : Game.Battle.EntityModel.EntityModel
	{
		[CompilerGenerated]
		private readonly HoldingCellModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HoldingCellClientModel _003CClientModel_003Ek__BackingField;

		public HoldingCellModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public HoldingCellClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public HoldingCellEntityModel(int id, HoldingCellModel serverModel)
			: base(0)
		{
		}
	}
}
