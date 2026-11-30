using UI;

namespace Game.Global
{
	public static class NicknameValidationRules
	{
		public static bool ValidateAdvice(string name, NicknameValidationDescription description, out IText error)
		{
			error = null;
			return false;
		}

		public static bool ValidateFinal(string name, NicknameValidationDescription description, out IText error)
		{
			error = null;
			return false;
		}
	}
}
