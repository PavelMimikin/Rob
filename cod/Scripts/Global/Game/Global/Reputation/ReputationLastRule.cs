using Models.References.Character.Customizer;

namespace Game.Global.Reputation
{
	public static class ReputationLastRule
	{
		public static bool TryGetLastCar(ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static bool TryGetLastHelicopter(ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static bool TryGetLastWeapon(ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static bool TryGetLastMask(ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static bool TryGetLastKeychain(ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static bool TryGetLastBag(ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static bool TryGetLastBody(CharacterSexDescription sex, ReputationViewModel viewModel, out string id)
		{
			id = null;
			return false;
		}

		public static int GetLastTattooGrade(ReputationViewModel viewModel)
		{
			return 0;
		}
	}
}
