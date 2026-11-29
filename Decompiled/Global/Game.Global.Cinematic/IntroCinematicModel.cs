using System.Collections.Generic;
using UnityEngine;

namespace Game.Global.Cinematic;

public class IntroCinematicModel
{
	public enum StartGameStates
	{
		WaitingToStart,
		Start,
		WhatIsYourNameAnimation,
		SelectNickName,
		Customization,
		FinishCustomizationAnimation,
		Prison
	}

	private readonly Dictionary<GameObject, bool> _gameObjectsToToggleVisibility;

	private bool _areGameObjectsVisible;

	public StartGameStates State { get; set; }

	public bool IsPlaying { get; set; }

	public bool IsCinematicCameraActive { get; set; }

	public bool IsBattleReadyRequested { get; set; }

	public bool AreGameObjectsVisible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void RegisterGameObject(GameObject gameObject)
	{
	}

	public void UnregisterGameObject(GameObject gameObject)
	{
	}
}
