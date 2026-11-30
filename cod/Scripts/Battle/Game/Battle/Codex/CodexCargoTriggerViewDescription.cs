using System;
using System.Collections.Generic;
using Core;
using Models.References;
using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle.Codex
{
	[Serializable]
	public class CodexCargoTriggerViewDescription : ISerializationCallbackReceiver
	{
		[SerializeField]
		[HideInInspector]
		private string _id;

		[field: SerializeField]
		public IdentifiedProperty<CodexDescription> Codex { get; private set; }

		[field: SerializeField]
		public List<IdentifiedProperty<CargoDescription>> Cargos { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
