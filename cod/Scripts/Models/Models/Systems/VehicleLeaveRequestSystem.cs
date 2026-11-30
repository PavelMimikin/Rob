using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.BattleCharacterStateModel;
using Models.Models.EnterLeaveVehicleRequest;
using Models.Models.VehicleLeave;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "enterLeaveVehicleRequest", "stateModel", "vehicleLeave" })]
	public class VehicleLeaveRequestSystem : System<ValueTuple<EnterLeaveVehicleRequestModel, IBattleCharacterStateModel, VehicleLeaveModel>>
	{
		protected override void Tick(ITick tick)
		{
		}

		public VehicleLeaveRequestSystem()
			: base(0)
		{
		}
	}
}
