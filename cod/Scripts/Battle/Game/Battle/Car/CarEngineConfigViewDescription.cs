using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Car
{
	[Serializable]
	public class CarEngineConfigViewDescription
	{
		private List<float>[] _fakeGearShiftsByRpm;

		private readonly List<float> _fakeGearShiftsByMaxVelocity;

		[field: Tooltip("RPM когда машина находится в проскальзовании или в воздухе, при этом водитель газует, ось X это время которое автомобиль находится в этом состоянии")]
		[field: SerializeField]
		public AnimationCurve SlippingRpmCurve { get; private set; }

		[field: SerializeField]
		[field: Tooltip("График добавочных оборотов ДВС при максимальной скорости")]
		public AnimationCurve AdditiveRpmForMaxVelocityCurve { get; private set; }

		[field: SerializeField]
		[field: Tooltip("График добавочных оборотов ДВС при отсечке")]
		public AnimationCurve CutoffAdditiveRpmCurve { get; private set; }

		[field: SerializeField]
		[field: Tooltip("Максимальное значение оборотов двигателя")]
		public int CutoffThreshold { get; private set; }

		[field: SerializeField]
		[field: Tooltip("График конвертации RPM по отношению к передаче")]
		public AnimationCurve[] RpmByGearConvertCurve { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public virtual void OnAfterDeserialize()
		{
		}

		private static void FillListWithFakeGearShiftsByCurve(List<float> list, AnimationCurve curve)
		{
		}

		public bool HasFakeGearShift(int gear, float fromRpm, float toRpm)
		{
			return false;
		}

		public bool HasFakeGearShift(float fromTimePastFromMaxSpeed, float toTimePastFromMaxSpeed)
		{
			return false;
		}
	}
}
