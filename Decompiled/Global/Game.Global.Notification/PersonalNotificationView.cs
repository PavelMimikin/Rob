using TMPro;
using UI;
using UnityEngine;

namespace Game.Global.Notification;

public class PersonalNotificationView : MonoBehaviour, INotificationView
{
	[SerializeField]
	private TextMeshProUGUI _text;

	[SerializeField]
	private Animation _animation;

	private GameObject _gameObject;

	private Transform _transform;

	public GameObject GameObject => null;

	public Transform Transform => null;

	public bool IsActive => false;

	public void SetMessage(string text)
	{
	}

	private void Update()
	{
	}

	public void Reset()
	{
	}

	private void OnDisable()
	{
	}
}
