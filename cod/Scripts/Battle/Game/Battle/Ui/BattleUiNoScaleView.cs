using Game.Battle.Car.Stats;
using Game.Battle.Entities.Player.Debug;
using Game.Battle.EntityModel.Helicopter.Stats.View;
using Game.Battle.EntityModel.Vehicles.Stats.Views;
using Game.Battle.Ui.Aim.Sights;
using UnityEngine;

namespace Game.Battle.Ui
{
	public class BattleUiNoScaleView : MonoBehaviour
	{
		[field: SerializeField]
		public DebugNetStatsView NetStatsView { get; private set; }

		[field: SerializeField]
		public CarStatsDebugView CarStatsView { get; private set; }

		[field: SerializeField]
		public HelicopterStatsDebugView HelicopterStatsView { get; private set; }

		[field: SerializeField]
		public VehicleStatsDebugView VehicleStatsView { get; private set; }

		[field: SerializeField]
		public AimSightsUiView AimSightsUiView { get; private set; }

		[field: SerializeField]
		public AimPointerView AimPointerView { get; private set; }
	}
}
