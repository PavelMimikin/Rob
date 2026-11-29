using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace UI;

public class GlobalNotificationView : MonoBehaviour, INotificationView
{
	public enum ColorType
	{
		Green,
		Red,
		Blue,
		Pink
	}

	public enum TextAlign
	{
		Left,
		Right
	}

	[SerializeField]
	private TextMeshProUGUI _text;

	[SerializeField]
	private TextMeshProUGUI _colorLeftText;

	[SerializeField]
	private TextMeshProUGUI _colorRightText;

	[SerializeField]
	private Animation _animation;

	[SerializeField]
	private EnumStateElement<ColorType> _typeStateGroup;

	[SerializeField]
	private GameObject _timerContainer;

	[SerializeField]
	private TextLabel<int> _time;

	[SerializeField]
	private Image _icon;

	public bool IsActive => false;

	public void SetMessage(string text, string colorText, ColorType state, TextAlign align)
	{
	}

	public void SetMessageWithTime(string text, string colorText, ColorType state, TextAlign align, long time)
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}

	public void SetIconSprite(Sprite sprite)
	{
	}

	public void Reset()
	{
	}
}
