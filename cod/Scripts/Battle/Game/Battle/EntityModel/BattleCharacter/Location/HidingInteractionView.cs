using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Locations;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Location
{
	public class HidingInteractionView : MonoBehaviour, IComponentContent
	{
		private readonly HashSet<ValueTuple<Collider, HidingObjectView>> _colliders;

		private int _crouchOnlyCount;

		private int _outsideVisionCount;

		private int _spatialStructId;

		public bool HasOutsideVision
		{
			get
			{
				return false;
			}
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnTriggerEnterCallback(int _, Collider collision)
		{
		}

		private void OnTriggerExitCallback(int _, Collider collision)
		{
		}

		public bool IsHidden(bool isCrouching)
		{
			return false;
		}

		void IComponentContent.ResetOnDisposeContent()
		{
		}
	}
}
