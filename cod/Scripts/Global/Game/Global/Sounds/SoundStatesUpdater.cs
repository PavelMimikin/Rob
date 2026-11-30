using Content.ContentWrappers;
using Core.Updater;
using Game.Common;
using UnityEngine;

namespace Game.Global.Sounds
{
	public class SoundStatesUpdater : IUpdater
	{
		private readonly SpaceSoundModel _spaceSoundModel;

		private readonly NotInstantiateLoadedContent<GlobalScreenContent> _globalScreenContent;

		private readonly GameObject _mainEventObject;

		private bool _isStarted;

		private SpaceSoundStates? _state;

		public SoundStatesUpdater(SpaceSoundModel spaceSoundModel, NotInstantiateLoadedContent<GlobalScreenContent> globalScreenContent, GameObject mainEventObject)
		{
		}

		public void Update()
		{
		}
	}
}
