using System;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.CharacterController;
using Models.Models.Crouch;
using Models.Models.CrouchSitDown;
using Models.Models.CrouchStandUp;
using Models.Models.Intention;
using Models.Models.Request;
using Models.Models.Sprint;
using Models.References.Input;

namespace Models.Systems
{
	[TupleElementNames(new string[] { "id", "crouchModel", "crouchRequest", "crouchIntention", "sprintModel", "character" })]
	public class CrouchSystem : System<ValueTuple<int, CrouchModel, RequestModel<CrouchInputDescription>, IntentionModel, SprintModel, CharacterControllerModel>>
	{
		private readonly CrouchStandUpModel _crouchStandUpModel;

		private readonly CrouchSitDownModel _crouchSitDownModel;

		public CrouchSystem(CrouchStandUpModel crouchStandUpModel, CrouchSitDownModel crouchSitDownModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private bool CheckCrouch(SprintModel sprintModel)
		{
			return false;
		}

		private void StandUp(int id, CrouchModel crouchModel, long now, CharacterControllerModel character)
		{
		}

		private void SitDown(CrouchModel crouchModel, long now, CharacterControllerModel character)
		{
		}
	}
}
