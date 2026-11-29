namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterVisibleModel
{
	public bool IsVisible => false;

	public bool IsFullHide => false;

	public int HideCharacterCameraDistanceCounter { get; set; }

	public int HideCharacterArrestedCounter { get; set; }
}
