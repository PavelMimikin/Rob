using Models.References;

namespace Models.Utils.Tutorial
{
	public static class TutorialRules
	{
		public static bool IsPrisonTattooMasterStep(TutorialStepDescription step)
		{
			return false;
		}

		public static bool IsHubTraderStep(TutorialStepDescription step)
		{
			return false;
		}

		public static bool IsStepCompleted(TutorialStepDescription currentStep, TutorialStepDescription requiredStep)
		{
			return false;
		}

		public static bool IsStepReached(TutorialStepDescription currentStep, TutorialStepDescription requiredStep)
		{
			return false;
		}

		public static bool IsFinished(TutorialStepDescription step)
		{
			return false;
		}
	}
}
