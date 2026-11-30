using System;
using System.Collections.Generic;
using System.Diagnostics;
using Core;
using Kefir.InspectorAttributes;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	[InfoBox("Настройки боевой помощи.", KMessageType.Info, "https://confluence.i.kefir.games/pages/viewpage.action?pageId=183207482")]
	public class BattleAssistanceViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public struct TargetPointDistanceNode
		{
			public TargetPointRange Range;

			public float Distance;
		}

		[Serializable]
		public struct RectScaleDistanceNode
		{
			public float Distance;

			public float Scale;
		}

		[Serializable]
		private class BattleAssistanceWeaponDescriptionNode : ISerializationCallbackReceiver
		{
			[HideInInspector]
			[SerializeField]
			private string _id;

			[field: SerializeField]
			public IdentifiedProperty<WeaponDescription> WeaponDescription { get; private set; }

			[field: SerializeField]
			public BattleAssistanceWeaponViewDescription ViewDescription { get; private set; }

			public void OnBeforeSerialize()
			{
			}

			public void OnAfterDeserialize()
			{
			}
		}

		[SerializeField]
		private TargetPointDistanceNode[] _targetPointDistances;

		[SerializeField]
		private RectScaleDistanceNode[] _rectScaleDistances;

		[SerializeField]
		private BattleAssistanceWeaponDescriptionNode[] _battleAssistanceWeaponDescriptionNodes;

		public readonly Dictionary<TargetPointRange, float> TargetPointDistances;

		public readonly Dictionary<WeaponDescription, BattleAssistanceWeaponViewDescription> BattleAssistanceWeaponViewDescriptions;

		[field: SerializeField]
		public AimAssistViewDescription AimAssistViewDescription { get; private set; }

		[field: SerializeField]
		public AutoAimViewDescription AutoAimViewDescription { get; private set; }

		[field: Space]
		[field: SerializeField]
		public float MinDistance { get; private set; }

		[field: SerializeField]
		public int RegularGridCellSize { get; private set; }

		public float GetRectScale(float distance)
		{
			return 0f;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		[Conditional("DEVELOP")]
		public void UpdateParametersCheatsOnly(float minDistance, int regularGridCellSize)
		{
		}

		[Conditional("DEVELOP")]
		public void GetCurrentValuesCheatsOnly(List<Func<object>> values)
		{
		}
	}
}
