using Game;
using Game.Start;
using UnityEngine;

namespace Start;

public class UnityEntry : MonoBehaviour
{
	[SerializeField]
	private ViewContainer _viewContainer;

	private global::Game.Game _game;

	public global::Game.Game Game => null;

	public Options Options => null;

	private void Awake()
	{
	}

	private void ApplyDeepLinkConfig(string url)
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void OnDestroy()
	{
	}
}
