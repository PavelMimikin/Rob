using Models.References.Roulette;
using UnityEngine;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public static class RouletteDialogBetsInputRules
	{
		private static readonly int _rouletteLayerMask;

		private static readonly RaycastHit[] _hitResults;

		private const float _maxDistance = 10f;

		public static RouletteBetDescription GetBetAtScreenPoint(RouletteView rouletteView, Camera camera, Vector2 screenPoint)
		{
			return null;
		}
	}
}
