using System.Runtime.CompilerServices;
using Models.Data.Settlement.Loot;
using Models.Models.PrimitiveModel;
using Models.Models.SetPosition;

namespace Models.Models.PlotLoot
{
	public class PlotLootModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetPositionModel _003CPositionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<long> _003CRemoveTsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CHasCargo_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public SetPositionModel PositionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CPositionModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<long> RemoveTsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRemoveTsModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> HasCargo
		{
			[CompilerGenerated]
			get
			{
				return _003CHasCargo_003Ek__BackingField;
			}
		}

		public PlotLootModel(int id, PlotLootData data)
		{
		}
	}
}
