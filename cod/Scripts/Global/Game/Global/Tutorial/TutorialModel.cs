using Models.References;

namespace Game.Global.Tutorial
{
	public class TutorialModel
	{
		public TutorialStepDescription Step { get; private set; }

		public int? SubStep { get; private set; }

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		public bool IsActiveStep(TutorialStepDescription step)
		{
			return false;
		}

		public bool IsActiveStep(TutorialStepDescription step, int subStep)
		{
			return false;
		}

		public bool IsStepCompleted(TutorialStepDescription step)
		{
			return false;
		}

		public void SetStep(TutorialStepDescription step)
		{
		}

		public void SetSubStep(int subStep)
		{
		}

		public void ResetSubStep()
		{
		}
	}
}
