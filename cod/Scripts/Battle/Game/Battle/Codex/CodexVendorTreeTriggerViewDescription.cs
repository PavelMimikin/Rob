using System;
using System.Collections.Generic;
using Core;
using Models.References;
using Models.References.VendorTree;
using UnityEngine;

namespace Game.Battle.Codex
{
	[Serializable]
	public class CodexVendorTreeTriggerViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<CodexDescription> Codex { get; private set; }

		[field: SerializeField]
		public List<IdentifiedProperty<VendorTreeNodeDescription>> Nodes { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
