using UI;
using UnityEngine;

namespace Game.Global.PlotAlarm.View;

public class EvictedAlarmNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private Animation _animation;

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
