using Models.Data.Settlement.Vehicle;
using Models.References.Helicopter;

namespace Models.Data
{
	public class PlotHelicopterData : PlotVehicleData<HelicopterDescription>
	{
		public PlotHelicopterData(DatabaseHelicopterSlotData data)
			: base((DatabaseVehicleSlotData<HelicopterDescription>)null)
		{
		}
	}
}
