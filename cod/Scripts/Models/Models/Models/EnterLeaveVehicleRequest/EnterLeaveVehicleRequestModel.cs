using Models.References.Input;

namespace Models.Models.EnterLeaveVehicleRequest
{
	public class EnterLeaveVehicleRequestModel
	{
		public bool IsRequested { get; private set; }

		public EnterLeaveVehicleInputDescription Request { get; private set; }

		public int TargetEntityId { get; private set; }

		public void SetRequest(EnterLeaveVehicleInputDescription request, int targetEntityId)
		{
		}

		public void Clear()
		{
		}
	}
}
