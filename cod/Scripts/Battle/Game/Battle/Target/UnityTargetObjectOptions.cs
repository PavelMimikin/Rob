using System;
using Game.Targets;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Serializable]
	public abstract class UnityTargetObjectOptions
	{
		public enum OptionsType
		{
			ByDistance = 0,
			ByEntity = 1,
			ByEntityHit = 2
		}

		[SerializeField]
		public int EntityId;

		[SerializeField]
		public LocalizedString TargetName;

		[SerializeField]
		public Transform InteractPosition;

		[SerializeField]
		protected OptionsType _optionsType;

		[SerializeField]
		public RaycastTargetOptions RaycastTargetOptions;

		[SerializeField]
		protected Collider[] _colliders;

		[SerializeField]
		private float _distance;

		private UnityRaycastTargetOptions[] _options;

		protected UnityTargetObjectOptions(int entityId, LocalizedString targetName, Transform interactPosition, OptionsType optionsType, RaycastTargetOptions raycastTargetOptions, Collider[] colliders, float distance)
		{
		}

		public abstract ITargetObject Build(int entityId, TargetHintObject targetHintObject);

		public abstract ITargetObject Build(TargetHintObject targetHintObject);

		public void SetExternalOptions(UnityRaycastTargetOptions[] options)
		{
		}

		public void SetColliders(Collider[] colliders)
		{
		}

		protected UnityRaycastTargetOptions GetOptions()
		{
			return null;
		}

		protected UnityRaycastTargetOptions GetOptions(int entityId)
		{
			return null;
		}
	}
}
