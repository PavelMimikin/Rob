using Framework.Replication.Data.Primitive;
using Models.Data.Settlement;
using Models.References.Builder;
using Models.References.CargoProductionWorkbench;

namespace Models.Models.PlotOutbuildingSlot
{
	public class PlotOutbuildingSlotModel
	{
		private readonly IPrimitiveData<OutbuildingDescription> _commonData;

		private readonly PlotOutbuildingSlotClientData _clientData;

		public OutbuildingDescription Description
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public CargoProductionWorkbenchRecipeDescription CargoProductionWorkbenchActiveRecipe
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public PlotOutbuildingSlotModel(IPrimitiveData<OutbuildingDescription> commonData, PlotOutbuildingSlotClientData clientData)
		{
		}
	}
}
