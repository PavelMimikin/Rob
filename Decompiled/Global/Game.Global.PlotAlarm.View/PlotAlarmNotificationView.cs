using UI;
using UnityEngine;
using UnityEngine.Localization;
using Utils.UiState;

namespace Game.Global.PlotAlarm.View;

public class PlotAlarmNotificationView : MonoBehaviour, INotificationView
{
	public enum NotificationState
	{
		Self,
		User,
		UserWithSettlement
	}

	[SerializeField]
	private Animation _animation;

	[field: SerializeField]
	public TextLabel<LocalizedString, int> LocationTextLabel { get; private set; }

	[field: SerializeField]
	public TextLabel<string> DescriptionWithUsernameTextLabel { get; private set; }

	[field: SerializeField]
	public EnumStateElement<NotificationState> State { get; private set; }

	public bool IsActive => false;

	public void Play()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}

	public void Reset()
	{
	}
}
