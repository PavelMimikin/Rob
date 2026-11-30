using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Cars;
using Game.Battle.Entities.Car.Models;
using UnityEngine;

namespace Game.Battle.BurnoutSmokeVfxSpawner
{
	public class BurnoutSmokeVfxModel
	{
		[TupleElementNames(new string[] { "carWheelClientData", "vfx", "lightProbesGraphicsBufferId", "transform" })]
		public readonly List<ValueTuple<CarWheelClientData, BurnoutSmokeVfx, int, Transform>> AddedVfxes;

		[TupleElementNames(new string[] { "carWheelClientData", "vfx" })]
		public readonly List<ValueTuple<CarWheelClientData, BurnoutSmokeVfx>> RemovedVfxes;

		[TupleElementNames(new string[] { "carWheelClientData", "vfx", "velocity" })]
		public readonly List<ValueTuple<CarWheelClientData, BurnoutSmokeVfx, float>> VfxesToChangeSmokeThickness;

		public void Clear()
		{
		}
	}
}
