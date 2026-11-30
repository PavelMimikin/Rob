using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement;
using Models.Models.PlotSlot;
using Models.Models.PrimitiveModel;
using Models.References;

namespace Models.Models.Settlement
{
	public class SettlementModel
	{
		private readonly SettlementCommonPartData _commonPartData;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> _003CSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<int> _003CSpotsPresetIndex_003Ek__BackingField;

		public IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> Slots
		{
			[CompilerGenerated]
			get
			{
				return _003CSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<int> SpotsPresetIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotsPresetIndex_003Ek__BackingField;
			}
		}

		public bool HasOwner
		{
			get
			{
				return false;
			}
		}

		public long OwnerPublicId
		{
			get
			{
				return 0L;
			}
		}

		public string OwnerNickname
		{
			get
			{
				return null;
			}
		}

		public string OwnerClanTag
		{
			get
			{
				return null;
			}
		}

		public bool IsSectorHasOwner
		{
			get
			{
				return false;
			}
		}

		public bool IsCentralSectorHasOwner
		{
			get
			{
				return false;
			}
		}

		public SettlementModel(SettlementData settlementData)
		{
		}

		public bool IsOwner(long publicId)
		{
			return false;
		}

		public bool IsSettler(long publicId)
		{
			return false;
		}
	}
}
