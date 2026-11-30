using System.Collections.Generic;
using Framework.Core.Now;
using Game.Battle.Entities.Player.Camera;
using Models.Models.InteractRaycast;
using UnityEngine;

namespace Game.Battle.Target.Debug
{
	public class TargetSystemDebugRendererGizmosDrawer
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly InteractRaycastModel _interactRaycastModel;

		private readonly INow _now;

		private readonly Dictionary<byte, Color> _defaultSurfaceTypesColors;

		public TargetSystemDebugRendererGizmosDrawer(BattleCameraModel cameraModel, IBattleEntitiesModel battleEntitiesModel, InteractRaycastModel interactRaycastModel, INow now)
		{
		}
	}
}
