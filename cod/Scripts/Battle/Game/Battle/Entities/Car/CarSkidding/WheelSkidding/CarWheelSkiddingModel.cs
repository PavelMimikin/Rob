using System;
using System.Runtime.CompilerServices;
using Content.Disposable;
using Game.Battle.Cars;
using Game.Battle.Entities.Car.Models;

namespace Game.Battle.Entities.Car.CarSkidding.WheelSkidding
{
	public class CarWheelSkiddingModel
	{
		public IDisposableContent<SkidTrail> CurrentSkidTrail;

		[TupleElementNames(new string[] { "carWheelClientData", "vfx" })]
		public ValueTuple<CarWheelClientData, BurnoutSmokeVfx> CurrentBurnoutSmokeVfx;

		[TupleElementNames(new string[] { "carWheelClientData", "vfx" })]
		public ValueTuple<CarWheelClientData, BurnoutSmokeVfx> CurrentDustSmokeVfx;

		public byte CurrentSkiddingSurfaceType;

		public byte CurrentDustingSurfaceType;

		public bool IsCurrentSkidding;

		public bool IsCurrentDusting;

		public float SlipRatio { get; set; }

		public bool IsSlipRatioSkidding { get; set; }

		public bool IsSlipAngleSkidding { get; set; }

		public bool IsBurnoutSkidding { get; set; }

		public bool IsSkidding { get; set; }

		public bool IsDusting { get; set; }

		public float VelocityLength { get; set; }
	}
}
