using System.Collections.Generic;
using Core;
using Core.Updater;
using UnityEngine;

namespace Game.Global.Sounds
{
	public class UISoundEventViewUpdater : IUpdater
	{
		private readonly UISoundEnumViewDescriptions[] _soundViewDescriptions;

		private readonly GameObject _uiEventObject;

		private readonly Queue<string> _postedKeys;

		public UISoundEventViewUpdater(UISoundEnumViewDescriptions[] soundViewDescriptions, UISoundEventView[] views, GameObject uiEventObject, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void PostSound(string eventKey)
		{
		}

		private bool TryPost(UISoundEnumViewDescriptions descriptions, string eventKey)
		{
			return false;
		}
	}
}
