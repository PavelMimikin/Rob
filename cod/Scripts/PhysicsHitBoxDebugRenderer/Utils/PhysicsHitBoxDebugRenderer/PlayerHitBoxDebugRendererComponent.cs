using System;
using ClientCore.Time;
using Models.HitBox.Data;
using Models.Models.HitBoxes;
using Models.Physics.PhysicsBodies;
using UnityEngine;

namespace Utils.PhysicsHitBoxDebugRenderer
{
	public class PlayerHitBoxDebugRendererComponent : MonoBehaviour
	{
		public bool DrawShapes;

		public bool DrawLocalAABB;

		public bool DrawGlobalAABB;

		[Header("Caution! May cause significant fps drop")]
		public bool DrawInterpolated;

		public bool DrawPredictedPlayer;

		private readonly IPlayerHitBoxDebugRenderer _playerHitBoxDebugRenderer;

		private HitBoxesModel _hitBoxesModel;

		private HitBoxesModel _playerDebugHitBoxesModel;

		private Func<PhysicsBodyId> _getPlayerBodyId;

		private TimeModel _time;

		private HitBoxesData _interpolatedHitBoxes;

		private HitBoxesData _interpolatedPlayerHitBoxes;

		public void Init(HitBoxesModel hitBoxesModel, HitBoxesModel playerDebugHitBoxesModel, Func<PhysicsBodyId> getPlayerBodyId, TimeModel time)
		{
		}

		public void Clear()
		{
		}

		private HitBoxesData GetDebugHitBoxes(HitBoxesModel hitBoxesModel, HitBoxesData interpolatedData, bool isInterpolated, long now)
		{
			return null;
		}

		private HitBoxesData GetInterpolatedHitBoxes(HitBoxesModel hitBoxesModel, HitBoxesData hitBoxesData, long now)
		{
			return null;
		}

		private void ClearHitBoxes(HitBoxesData hitBoxesData)
		{
		}
	}
}
