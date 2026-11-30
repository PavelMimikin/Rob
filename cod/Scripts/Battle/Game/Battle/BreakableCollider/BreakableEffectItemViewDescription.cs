using System;
using System.Collections.Generic;
using Core;
using Framework.Core.Identified;
using Game.Battle.Entities.BreakableEffect;
using Models.References.BreakableCollider;
using UnityEngine;

namespace Game.Battle.BreakableCollider
{
	[Serializable]
	public class BreakableEffectItemViewDescription : IIdentified, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<BreakableColliderHitTypeViewDescription> _list;

		private readonly Dictionary<string, BreakableColliderHitTypeViewDescription> _dictionary;

		[field: SerializeField]
		public IdentifiedProperty<BreakableEffectViewDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}

		public bool TryGetValue(BreakableColliderHitTypeDescription description, out BreakableColliderHitTypeViewDescription viewDescription)
		{
			viewDescription = null;
			return false;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
