using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Utils.GlobalWind
{
	public class GlobalWindController : MonoBehaviour
	{
		private const int _targetAnimationTimeDuration = 600;

		private static readonly int _globalWindDirection;

		private static readonly int _globalWindCrossDirection;

		private static readonly int _globalWindStrength;

		private static readonly float2 _defaultWindDirection;

		[SerializeField]
		private GlobalWindSettings _globalWindSettings;

		[SerializeField]
		private bool _debugMode;

		[SerializeField]
		private Vector2 _debugWindDirectionXZ;

		[Range(0f, 1f)]
		[SerializeField]
		private float _debugWindStrength;

		private System.Random _random;

		private List<WindState> _windStates;

		private int _fullTimelineDuration;

		public static float2 GlobalWindDirectionXZ { get; private set; }

		public static float GlobalWindStrength { get; private set; }

		public bool NeedToInitialize
		{
			get
			{
				return false;
			}
		}

		public void Initialize(int randomSeed)
		{
		}

		public void ManualUpdate(long nowTimeInTicks)
		{
		}

		private float2 GetRandomWindDirection()
		{
			return default(float2);
		}

		private float GetRandomWindStrength(WindModeSettings windModeSettings)
		{
			return 0f;
		}
	}
}
