using System.Collections.Generic;
using AK.Wwise;
using Core;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.Models.Roulette;
using Models.References.Roulette;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteWheelViewUpdater : IUpdater
	{
		private readonly RouletteModel _model;

		private readonly RouletteWheelView _view;

		private readonly SoundEmitter _soundEmitter;

		private readonly Dictionary<string, Event> _sounds;

		private RoulettePhaseDescription _lastPhase;

		private readonly long _phaseSumDuration;

		public RouletteWheelViewUpdater(RouletteModel model, RouletteWheelView view, RouletteWheelSoundEnumViewDescriptions soundViewDescriptions, SoundEmitter soundEmitter, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void OnSoundEventPosted(string eventKey)
		{
		}
	}
}
