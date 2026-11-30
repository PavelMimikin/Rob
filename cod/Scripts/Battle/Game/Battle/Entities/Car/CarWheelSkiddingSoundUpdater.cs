using System;
using System.Runtime.CompilerServices;
using AK.Wwise;
using Core;
using Game.Battle.ContactType;
using Game.Battle.Entities.Car.CarSkidding.WheelSkidding;
using Game.Battle.Entities.Car.Models;
using Game.Battle.EntityModel.Car;
using Game.Battle.EntityModel.Water;
using Game.Global.Car;
using UnityEngine;

namespace Game.Battle.Entities.Car
{
	public class CarWheelSkiddingSoundUpdater : LODUpdater
	{
		private const float _defaultSlip = 0f;

		private const float _toRtpc = 500f;

		[TupleElementNames(new string[] { "carWheelClientData", "skiddingModel", "wheelIndex" })]
		private readonly ValueTuple<CarWheelClientData, CarWheelSkiddingModel, int>[] _wheelItems;

		private static readonly Quaternion _frontBurnoutRotation;

		private static readonly Quaternion _defaultBurnoutRotation;

		private readonly SurfaceTypeViewDescriptions _surfaceTypes;

		private readonly CarClientModel _clientModel;

		private readonly GameObject _soundEmitter;

		private readonly float _maxSlipRatio;

		private readonly WheelDrive _wheelDrive;

		private readonly WorldWaterZonesClientModel _waterZonesModel;

		private readonly bool _hasWaterZones;

		private readonly RTPC _skiddingRtpc;

		private byte _surface;

		private float _slip;

		private bool _isBurnoutSkidding;

		public CarWheelSkiddingSoundUpdater(CarClientModel clientModel, GameObject soundEmitter, SurfaceTypeViewDescriptions surfaceTypes, RTPC skiddingRtpc, float maxSlipRatio, WheelDrive wheelDrive, WorldWaterZonesClientModel waterZonesModel, bool hasWaterZones, IRegisterDisposable registerDisposable, params int[] wheelIndices)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private ValueTuple<CarWheelClientData, CarWheelSkiddingModel, int> GetMostSlippedWheelItem()
		{
			return default(ValueTuple<CarWheelClientData, CarWheelSkiddingModel, int>);
		}

		private void SetSurfaceSwitch(byte surfaceType)
		{
		}
	}
}
