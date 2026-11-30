using System.Collections.Generic;
using Content.Disposable;
using Core;
using Core.Updater;
using Models.References.Roulette;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette
{
	public class RouletteViewBetStackUpdater : IUpdater
	{
		private readonly RouletteBetView _betView;

		private readonly RouletteChipsStackModel _stackModel;

		private readonly RouletteChipViewDescriptions _rouletteChipViewDescriptions;

		private readonly RouletteViewDescriptions _viewDescriptions;

		private readonly Vector3 _betPosition;

		private readonly List<IDisposableContent<ChipView>> _chipContents;

		private readonly int[] _wasCounts;

		private IDisposableContent<Transform> _myChipMarkerContent;

		private IDisposableContent<RouletteDollyView> _dollyMarkerContent;

		private bool _wasMyBet;

		private bool _needDolly;

		public RouletteViewBetStackUpdater(RouletteBetView betView, RouletteChipsStackModel stackModel, BattleScreenContent battleScreenContent, RegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RedrawChipViews()
		{
		}

		private Vector3 GetNoisedOffset(RouletteChipDescription chipDescription, int chipIndexInStack, float stackBaseRotation)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		private bool HasChanges()
		{
			return false;
		}

		private void UpdateChanges()
		{
		}

		private void ClearChipViews()
		{
		}
	}
}
