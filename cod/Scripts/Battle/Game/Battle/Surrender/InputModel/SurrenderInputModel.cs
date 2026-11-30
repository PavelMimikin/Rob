using System.Runtime.CompilerServices;
using Game.Battle.Inputs;

namespace Game.Battle.Surrender.InputModel
{
	public class SurrenderInputModel
	{
		public class KeyboardInputModel
		{
			[CompilerGenerated]
			private readonly Game.Battle.Inputs.InputModel _003CStartSurrender_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Game.Battle.Inputs.InputModel _003CStopSurrender_003Ek__BackingField;

			[CompilerGenerated]
			private readonly Game.Battle.Inputs.InputModel _003CStopSurrenderWithBackAction_003Ek__BackingField;

			public Game.Battle.Inputs.InputModel StartSurrender
			{
				[CompilerGenerated]
				get
				{
					return _003CStartSurrender_003Ek__BackingField;
				}
			}

			public Game.Battle.Inputs.InputModel StopSurrender
			{
				[CompilerGenerated]
				get
				{
					return _003CStopSurrender_003Ek__BackingField;
				}
			}

			public Game.Battle.Inputs.InputModel StopSurrenderWithBackAction
			{
				[CompilerGenerated]
				get
				{
					return _003CStopSurrenderWithBackAction_003Ek__BackingField;
				}
			}
		}

		public class TouchInputModel
		{
			[CompilerGenerated]
			private readonly Game.Battle.Inputs.InputModel _003CSurrender_003Ek__BackingField;

			public Game.Battle.Inputs.InputModel Surrender
			{
				[CompilerGenerated]
				get
				{
					return _003CSurrender_003Ek__BackingField;
				}
			}
		}

		[CompilerGenerated]
		private readonly KeyboardInputModel _003CKeyboardInput_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TouchInputModel _003CTouchInput_003Ek__BackingField;

		public KeyboardInputModel KeyboardInput
		{
			[CompilerGenerated]
			get
			{
				return _003CKeyboardInput_003Ek__BackingField;
			}
		}

		public TouchInputModel TouchInput
		{
			[CompilerGenerated]
			get
			{
				return _003CTouchInput_003Ek__BackingField;
			}
		}
	}
}
