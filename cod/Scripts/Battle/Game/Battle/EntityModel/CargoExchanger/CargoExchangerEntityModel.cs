using System.Runtime.CompilerServices;
using Game.Battle.Markers;
using Models.Models.CargoExchanger;

namespace Game.Battle.EntityModel.CargoExchanger
{
	public class CargoExchangerEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly CargoExchangerModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TriggerFirstLookMarkerModel _003CTriggerFirstLookMarkerModel_003Ek__BackingField;

		public CargoExchangerModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public TriggerFirstLookMarkerModel TriggerFirstLookMarkerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerFirstLookMarkerModel_003Ek__BackingField;
			}
		}

		public CargoExchangerEntityModel(int id, CargoExchangerModel serverModel)
			: base(0)
		{
		}
	}
}
