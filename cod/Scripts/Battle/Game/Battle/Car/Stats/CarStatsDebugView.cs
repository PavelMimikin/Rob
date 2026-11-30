using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.Time;
using Game.Battle.EntityModel.Car;
using Models.Models.CarWheelModel;
using UnityEngine;

namespace Game.Battle.Car.Stats
{
	public class CarStatsDebugView : MonoBehaviour
	{
		private class CarDataContext
		{
			public Vector3 DeadReckoningCenterOfMassWorldPosition;

			public Quaternion DeadReckoningCenterOfMassWorldOrientation;

			public Vector3 DeadReckoningPivotWorldPosition;

			public Quaternion DeadReckoningPivotWorldOrientation;

			public Vector3 DeadReckoningBasisX;

			public Vector3 DeadReckoningBasisY;

			public Vector3 DeadReckoningBasisZ;

			public float LinearVelocityAlongZ;

			public float LinearVelocityAlongZKH;

			public float LinearVelocityMagnitude;

			public float AngularVelocityMagnitude;

			[CompilerGenerated]
			private readonly WheelDataContext _003CFlWheel_003Ek__BackingField;

			[CompilerGenerated]
			private readonly WheelDataContext _003CFrWheel_003Ek__BackingField;

			[CompilerGenerated]
			private readonly WheelDataContext _003CBlWheel_003Ek__BackingField;

			[CompilerGenerated]
			private readonly WheelDataContext _003CBrWheel_003Ek__BackingField;

			public WheelDataContext FlWheel
			{
				[CompilerGenerated]
				get
				{
					return _003CFlWheel_003Ek__BackingField;
				}
			}

			public WheelDataContext FrWheel
			{
				[CompilerGenerated]
				get
				{
					return _003CFrWheel_003Ek__BackingField;
				}
			}

			public WheelDataContext BlWheel
			{
				[CompilerGenerated]
				get
				{
					return _003CBlWheel_003Ek__BackingField;
				}
			}

			public WheelDataContext BrWheel
			{
				[CompilerGenerated]
				get
				{
					return _003CBrWheel_003Ek__BackingField;
				}
			}
		}

		private class WheelDataContext
		{
			public Vector3 DeadReckoningWorldPosition;

			public Vector3 LinkWorldDirection;

			public Quaternion LinkWorldDirectionOrientation;
		}

		[SerializeField]
		private GameObject _gameObject;

		[SerializeField]
		private CarViewDescriptions _carViewDescriptions;

		[DebugGUIPrint]
		public float CarForwardVelocityInMS;

		[DebugGUIPrint]
		public float CarForwardVelocityInKH;

		[DebugGUIPrint]
		public float CarLinearVelocityMagnitude;

		[DebugGUIPrint]
		public float CarAngularVelocityMagnitude;

		private CarEntityModel _carEntityModel;

		private TimeModel _timeModel;

		private readonly Dictionary<ICarWheelModel, WheelDataContext> _modelToContext;

		private bool _isEnabled;

		private CarStatsWheelsDebugTextType _wheelsDebugTextType;

		private bool _wheelsDebugTextDrawOnWheelsToggle;

		private CarStatsWheelsDebugDrawType _wheelsDebugDrawType;

		private readonly CarDataContext _carDataContext;

		private const int _curveDrawIterations = 100;

		private readonly Vector3[] _curveLine;

		private void Start()
		{
		}

		public void SetEnabled(bool value)
		{
		}

		public void SetCar(CarEntityModel carEntityModel)
		{
		}

		public void SetTime(TimeModel timeModel)
		{
		}

		public void SetWheelsDebugTextType(CarStatsWheelsDebugTextType wheelsDebugTextType)
		{
		}

		public void SetWheelsDebugTextDrawOnWheelsToggle(bool value)
		{
		}

		public void SetWheelsDebugDrawType(CarStatsWheelsDebugDrawType wheelsDebugDrawType)
		{
		}
	}
}
