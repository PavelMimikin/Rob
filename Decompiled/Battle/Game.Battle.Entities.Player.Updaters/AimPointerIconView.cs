using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Battle.Entities.Player.Updaters;

public class AimPointerIconView : MonoBehaviour
{
	public enum IconState
	{
		None,
		Kill,
		Armor
	}

	[SerializeField]
	private StateElementBase _iconState;

	[SerializeField]
	private Animation _armorBreakAnimation;

	[SerializeField]
	private Image _armorIcon;

	private bool _isArmorAnimPlay;

	public void SetState(IconState state)
	{
	}

	public void PlayArmorBreak()
	{
	}

	public void UpdateArmor()
	{
	}

	public void SetScale(float scale)
	{
	}
}
