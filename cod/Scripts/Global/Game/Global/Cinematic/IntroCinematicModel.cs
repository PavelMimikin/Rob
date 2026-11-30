using System.Collections.Generic;
using UnityEngine;

namespace Game.Global.Cinematic
{
	public class IntroCinematicModel
	{
		public enum StartGameStates
		{
			WaitingToStart = 0,
			Start = 1,
			WhatIsYourNameAnimation = 2,
			SelectNickName = 3,
			Customization = 4,
			FinishCustomizationAnimation = 5,
			Prison = 6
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
}
