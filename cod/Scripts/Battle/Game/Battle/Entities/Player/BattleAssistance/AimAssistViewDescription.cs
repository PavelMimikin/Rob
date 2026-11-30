using System;
using System.Collections.Generic;
using System.Diagnostics;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	[InfoBox("Настройки помощи прицеливания в режиме боевой помощи.", KMessageType.Info, "https://confluence.i.kefir.games/pages/viewpage.action?pageId=178156650")]
	public class AimAssistViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Header("Cancellation By Input")]
		[SerializeField]
		private float _cancellationInputMagnitude;

		[SerializeField]
		[Range(0f, 180f)]
		private float _cancellationAngleDegrees;

		[SerializeField]
		[Range(0f, 180f)]
		private float _recoilCompensationAngleDegrees;

		[field: Header("General")]
		[field: SerializeField]
		public bool IsAlwaysActive { get; private set; }

		[field: SerializeField]
		public float ReactivationDelay { get; private set; }

		public float CancellationInputSqrMagnitude { get; private set; }

		public float CancellationAngleCosinus { get; private set; }

		public float RecoilCompensationAngleCosinus { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		[Conditional("DEVELOP")]
		public void UpdateParametersCheatsOnly(bool alwaysActive, float reactivationDelay, float cancellationInputMagnitude, float cancellationAngleDegrees, float recoilCompensationAngleDegrees)
		{
		}

		[Conditional("DEVELOP")]
		public void GetCurrentValuesCheatsOnly(List<Func<object>> values)
		{
		}
	}
}
