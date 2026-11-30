using System.Runtime.CompilerServices;
using Game.Battle.EntityModel;
using Game.Battle.Markers;
using Models.Models.SettlementCash;

namespace Game.Battle.Entities.TaxPoint
{
	public class SettlementCashEntityModel : IEntityModel
	{
		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SettlementCashModel _003CServerModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TriggerFirstLookMarkerModel _003CTriggerFirstLookMarkerModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public SettlementCashModel ServerModel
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

		public SettlementCashEntityModel(int id, SettlementCashModel serverModel)
		{
		}
	}
}
