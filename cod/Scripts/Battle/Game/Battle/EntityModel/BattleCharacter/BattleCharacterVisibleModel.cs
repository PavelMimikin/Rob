namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterVisibleModel
	{
		public bool IsVisible
		{
			get
			{
				return false;
			}
		}

		public bool IsFullHide
		{
			get
			{
				return false;
			}
		}

		public int HideCharacterCameraDistanceCounter { get; set; }

		public int HideCharacterArrestedCounter { get; set; }
	}
}
