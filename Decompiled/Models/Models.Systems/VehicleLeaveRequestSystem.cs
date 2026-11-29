using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.EnterLeaveVehicleRequest;
using Models.Models.VehicleLeave;

namespace Models.Systems;

public class VehicleLeaveRequestSystem : System<(EnterLeaveVehicleRequestModel enterLeaveVehicleRequest, IBattleCharacterStateModel stateModel, VehicleLeaveModel vehicleLeave)>
{
	protected override void Tick(ITick tick)
	{
	}

	public VehicleLeaveRequestSystem()
		: base(0)
	{
	}
}
