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

namespace Models.Systems;

public class CrouchSystem : System<(int id, CrouchModel crouchModel, RequestModel<CrouchInputDescription> crouchRequest, IntentionModel crouchIntention, SprintModel sprintModel, CharacterControllerModel character)>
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
