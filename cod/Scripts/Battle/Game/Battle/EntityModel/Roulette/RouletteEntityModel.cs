using System.Runtime.CompilerServices;
using ClientCore.DataTickModel;
using Models.Models.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteEntityModel : EntityModel
	{
		private readonly IDataTickModel _dataTickModel;

		[CompilerGenerated]
		private readonly RouletteClientModel _003CClientModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RouletteModel _003CServerModel_003Ek__BackingField;

		public RouletteClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public RouletteModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public long LastUpdateTickIndex
		{
			get
			{
				return 0L;
			}
		}

		public RouletteEntityModel(int entityId, RouletteModel serverModel, IDataTickModel dataTickModel)
			: base(0)
		{
		}
	}
}
