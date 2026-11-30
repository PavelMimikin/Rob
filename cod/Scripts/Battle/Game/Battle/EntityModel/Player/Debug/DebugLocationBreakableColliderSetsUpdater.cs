using System.Collections.Generic;
using Core.Updater;
using Framework.Core.Collections;
using Models.Models.BreakableCollider;
using Models.Models.WorldEntities;
using Models.References.BreakableCollider;
using Models.References.Location;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugLocationBreakableColliderSetsUpdater : IUpdater
	{
		private const float _duration = 0.03f;

		private readonly Color[] _colors;

		private readonly LocationDescription _location;

		private readonly ReadOnly.Dictionary<int, BreakableColliderModel> _breakableColliderModels;

		private readonly List<List<Vector3>> _groups;

		public DebugLocationBreakableColliderSetsUpdater(LocationDescription location, BattleScreenView battleScreenView, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private void OnDrawGizmos()
		{
		}

		private void DrawLocationBreakableColliderSetDescription(LocationBreakableColliderSetDescription locationBreakableColliderSetDescription, Color color)
		{
		}

		private void DrawLabel(string text, Vector3 position, GUIStyle style)
		{
		}

		public void Update()
		{
		}
	}
}
