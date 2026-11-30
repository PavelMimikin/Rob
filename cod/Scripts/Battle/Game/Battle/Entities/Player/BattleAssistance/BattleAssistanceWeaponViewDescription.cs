using System;
using System.Collections.Generic;
using System.Diagnostics;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	[InfoBox("Настройки для оружия, используемые при боевой помощи\nКомбинирует в себе настройки для помощи в прицеливании и автоматической стрельбы.", KMessageType.Info, "https://confluence.i.kefir.games/pages/viewpage.action?pageId=183207482")]
	[CreateAssetMenu(fileName = "BattleAssistanceWeaponViewDescription", menuName = "ScriptableObjects/BattleAssistance/BattleAssistanceWeaponViewDescription")]
	public class BattleAssistanceWeaponViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public struct AimAssistWeaponSettings : ISerializationCallbackReceiver
		{
			public PowerDistanceNode[] PowerDistanceNodes;

			public float StickinessTime;

			public float StickinessTimeWithActiveAutoFire;

			[NonSerialized]
			public float MaxDistance;

			public Vector2 GetPower(float distance)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}

			public void OnBeforeSerialize()
			{
			}

			public void OnAfterDeserialize()
			{
			}
		}

		[Serializable]
		public struct AutoFireWeaponSettings
		{
			public float DelayBefore;

			public float DelayAfter;

			public float MaxDistance;

			[Header("SEMI AUTO ONLY")]
			public float MinDistanceRPM;

			public float MaxDistanceRPM;
		}

		[Serializable]
		public struct PowerDistanceNode
		{
			public float Distance;

			public Vector2 PowerPerAxis;
		}

		[SerializeField]
		[Range(0f, 1f)]
		private float _viewportCircle;

		[field: SerializeField]
		public AimAssistWeaponSettings AimAssistSettings { get; private set; }

		[field: SerializeField]
		public AutoFireWeaponSettings AutoFireSettings { get; private set; }

		public float MaxDistance { get; private set; }

		public float CircleRadius { get; private set; }

		[Conditional("DEVELOP")]
		public void UpdateParametersCheatsOnly(float stickinessTime, float delayBeforeFire, float delayAfterFire, float maxFireDistance, float viewportCircle)
		{
		}

		[Conditional("DEVELOP")]
		public void GetCurrentValuesCheatsOnly(List<Func<object>> values)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
