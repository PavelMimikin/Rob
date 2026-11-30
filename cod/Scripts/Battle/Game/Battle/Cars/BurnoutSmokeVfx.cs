using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.Car.Models;
using UnityEngine;

namespace Game.Battle.Cars
{
	public class BurnoutSmokeVfx : MonoBehaviour
	{
		[Serializable]
		public struct BurnoutParticleSystem : IEquatable<BurnoutParticleSystem>
		{
			public ParticleSystem system;

			public int particlesPerSecond;

			public WheelTypeRule playOnWheel;

			public MovementTypeRule playOnDirection;

			public bool Equals(BurnoutParticleSystem other)
			{
				return false;
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		public enum WheelTypeRule
		{
			Both = 0,
			Back = 1,
			Forward = 2
		}

		public enum MovementTypeRule
		{
			Both = 0,
			Back = 1,
			Forward = 2
		}

		[IsReadOnly]
		private struct BurnoutKey : IEquatable<BurnoutKey>
		{
			[CompilerGenerated]
			private readonly CarWheelClientData _003CCarWheelClientData_003Ek__BackingField;

			[CompilerGenerated]
			private readonly BurnoutParticleSystem _003CBurnoutSystem_003Ek__BackingField;

			public CarWheelClientData CarWheelClientData
			{
				[CompilerGenerated]
				get
				{
					return _003CCarWheelClientData_003Ek__BackingField;
				}
			}

			public BurnoutParticleSystem BurnoutSystem
			{
				[CompilerGenerated]
				get
				{
					return _003CBurnoutSystem_003Ek__BackingField;
				}
			}

			public BurnoutKey(CarWheelClientData carWheelClientData, BurnoutParticleSystem burnoutSystem)
			{
				_003CCarWheelClientData_003Ek__BackingField = null;
				_003CBurnoutSystem_003Ek__BackingField = default(BurnoutParticleSystem);
			}

			public bool Equals(BurnoutKey other)
			{
				return false;
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}

			public static bool operator ==(BurnoutKey left, BurnoutKey right)
			{
				return false;
			}

			public static bool operator !=(BurnoutKey left, BurnoutKey right)
			{
				return false;
			}
		}

		[SerializeField]
		private AnimationCurve velocityAffectionOnAlpha;

		[SerializeField]
		private List<BurnoutParticleSystem> burnoutSystems;

		private readonly Dictionary<BurnoutKey, Transform> _activeBurnoutSystems;

		private readonly Dictionary<BurnoutKey, float> _emissionCounters;

		private Color32 _startColor;

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		public void PlayVfx(CarWheelClientData carWheelClientData, int lightProbesGraphicsBufferId, Transform wheelTransform)
		{
		}

		private static bool IsValidBurnoutSystem(BurnoutParticleSystem system, CarWheelClientData carWheelClientData)
		{
			return false;
		}

		public void StopVfx(CarWheelClientData carWheelClientData)
		{
		}

		public void ChangeSmokeThickness(float currentVelocity)
		{
		}
	}
}
