using System.Runtime.CompilerServices;

namespace Game.Global.Inputs
{
	public class InputsEnabledModel
	{
		[CompilerGenerated]
		private readonly InputEnabledModel _003CBattle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputEnabledModel _003CCharacterControl_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InputEnabledModel[] _003CModels_003Ek__BackingField;

		public InputEnabledModel Battle
		{
			[CompilerGenerated]
			get
			{
				return _003CBattle_003Ek__BackingField;
			}
		}

		public InputEnabledModel CharacterControl
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterControl_003Ek__BackingField;
			}
		}

		public InputEnabledModel[] Models
		{
			[CompilerGenerated]
			get
			{
				return _003CModels_003Ek__BackingField;
			}
		}

		public InputsEnabledModel(InputActions inputActions)
		{
		}

		public void EnableAll()
		{
		}

		public void DisableAll()
		{
		}
	}
}
