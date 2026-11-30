using System;
using System.Runtime.CompilerServices;

namespace Models.Models.InitSteps
{
	public class InitStep
	{
		[CompilerGenerated]
		private readonly int _003CScore_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Action _003CAction_003Ek__BackingField;

		public int Score
		{
			[CompilerGenerated]
			get
			{
				return _003CScore_003Ek__BackingField;
			}
		}

		public Action Action
		{
			[CompilerGenerated]
			get
			{
				return _003CAction_003Ek__BackingField;
			}
		}

		public InitStep(int score, Action action)
		{
		}
	}
}
