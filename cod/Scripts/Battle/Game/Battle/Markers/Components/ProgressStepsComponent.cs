using System.Runtime.CompilerServices;

namespace Game.Battle.Markers.Components
{
	public sealed class ProgressStepsComponent
	{
		[CompilerGenerated]
		private readonly int _003CMaxSteps_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CPerStepTs_003Ek__BackingField;

		public long EndTs { get; set; }

		public int Step { get; set; }

		public int MaxSteps
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxSteps_003Ek__BackingField;
			}
		}

		public long PerStepTs
		{
			[CompilerGenerated]
			get
			{
				return _003CPerStepTs_003Ek__BackingField;
			}
		}

		public ProgressStepsComponent(long endTs, int currentStep, int maxSteps, long perStepTs)
		{
		}
	}
}
