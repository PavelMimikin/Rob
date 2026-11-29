using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.GrenadeExplosion;

public class GrenadesExplosionsModel
{
	public Nullable LastFlashExplosionPosition;

	public Queue<(Vector3 position, long startTs)> Explosions { get; }
}
