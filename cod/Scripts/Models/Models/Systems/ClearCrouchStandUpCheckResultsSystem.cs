using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CrouchStandUp;

namespace Models.Systems
{
	public class ClearCrouchStandUpCheckResultsSystem : IUpdateSystem
	{
		private readonly CrouchStandUpModel _crouchStandUpModel;

		public ClearCrouchStandUpCheckResultsSystem(CrouchStandUpModel crouchStandUpModel)
		{
		}

		public void Update(ITick tick)
		{
		}
	}
}
