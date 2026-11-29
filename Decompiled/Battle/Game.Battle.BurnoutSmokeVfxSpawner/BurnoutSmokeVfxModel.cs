using System.Collections.Generic;
using Game.Battle.Cars;
using Game.Battle.Entities.Car.Models;
using UnityEngine;

namespace Game.Battle.BurnoutSmokeVfxSpawner;

public class BurnoutSmokeVfxModel
{
	public readonly List<(CarWheelClientData carWheelClientData, BurnoutSmokeVfx vfx, int lightProbesGraphicsBufferId, Transform transform)> AddedVfxes;

	public readonly List<(CarWheelClientData carWheelClientData, BurnoutSmokeVfx vfx)> RemovedVfxes;

	public readonly List<(CarWheelClientData carWheelClientData, BurnoutSmokeVfx vfx, float velocity)> VfxesToChangeSmokeThickness;

	public void Clear()
	{
	}
}
