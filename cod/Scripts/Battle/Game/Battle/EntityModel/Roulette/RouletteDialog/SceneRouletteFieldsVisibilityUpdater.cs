using System.Collections.Generic;
using Core;
using Core.Updater;
using Models.References.Roulette;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class SceneRouletteFieldsVisibilityUpdater : IUpdater
	{
		private readonly RouletteDialogModel _dialogModel;

		private readonly RouletteView _rouletteView;

		private RouletteBetDescription _hoverBet;

		private readonly Dictionary<RouletteBetDescription, bool[]> _fieldsByBets;

		private GameObject _betViewHover;

		public SceneRouletteFieldsVisibilityUpdater(RouletteDialogModel dialogModel, RouletteView rouletteView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateFieldsVisibility()
		{
		}

		private void ClearHovers()
		{
		}
	}
}
