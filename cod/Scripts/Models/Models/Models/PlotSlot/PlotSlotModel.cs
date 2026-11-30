using System.Runtime.CompilerServices;
using Models.Data.Settlement;
using Models.Models.SettlementPlotBaseModel;
using Models.References;

namespace Models.Models.PlotSlot
{
	public class PlotSlotModel : global::Models.Models.SettlementPlotBaseModel.SettlementPlotBaseModel, ISettlementPlotBaseModel
	{
		private readonly SettlementPlotCommonPartData _commonPartData;

		private readonly SettlementPlotClientPartData _clientPartData;

		[CompilerGenerated]
		private readonly PlotSlotDescription _003CPlotSlotDescription_003Ek__BackingField;

		public PlotSlotDescription PlotSlotDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotSlotDescription_003Ek__BackingField;
			}
		}

		public int SpotIndex
		{
			get
			{
				return 0;
			}
		}

		public bool IsLocked
		{
			get
			{
				return false;
			}
		}

		public bool IsReservedForMove
		{
			get
			{
				return false;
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

		public string OwnerClanId
		{
			get
			{
				return null;
			}
		}

		public string OwnerClanName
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

		public bool HasLockedSpot
		{
			get
			{
				return false;
			}
		}

		public int LockedSpotIndex
		{
			get
			{
				return 0;
			}
		}

		public bool IsPlotUnderConstruction
		{
			get
			{
				return false;
			}
		}

		public bool IsBlockingColliderActive
		{
			get
			{
				return false;
			}
		}

		public bool CanSpawn
		{
			get
			{
				return false;
			}
		}

		public PlotSlotModel(PlotSlotDescription plotSlotDescription, PlotSlotData plotSlotData)
			: base(null, null)
		{
		}

		public bool IsOwner(long publicId)
		{
			return false;
		}
	}
}
