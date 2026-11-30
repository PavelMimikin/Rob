using Models.Models.CharacterController;

namespace Models.Models.CrouchSitDown
{
	public class CrouchSitDownModel
	{
		public bool CheckFreeSpaceToSitDown(CharacterControllerModel character)
		{
			return false;
		}

		private bool IsNotInDeepWater(CharacterControllerModel character)
		{
			return false;
		}
	}
}
