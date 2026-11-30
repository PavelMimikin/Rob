using System;
using System.Collections.Generic;
using System.Numerics;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeCollisionPointsDebugViewUpdater : IUpdater
	{
		private readonly GrenadeCollisionPointModel _collisionPoint;

		private readonly bool _enabled;

		private readonly bool _debugAdditionalData;

		private readonly List<ValueTuple<Vector3, Vector3, Color>> _collisionPoints;

		private readonly Color[] _collisionPointsColor;

		private readonly Color _defaultSurfaceTypeColor;

		private readonly Dictionary<byte, Color> _surfaceTypeColors;

		private const float _contactPointRadius = 0.2f;

		private const float _normalLength = 0.5f;

		public GrenadeCollisionPointsDebugViewUpdater(GrenadeCollisionPointModel collisionPoint, bool enabled, bool debugAdditionalData)
		{
		}

		public void Update()
		{
		}
	}
}
