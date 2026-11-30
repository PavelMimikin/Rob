using System;
using Core;
using Framework.Core.Identified;
using Models.References;
using UI;
using UnityEngine;

namespace Game.Global.Codex
{
	[Serializable]
	public class CodexViewDescription : IIdentified
	{
		[field: SerializeField]
		public IdentifiedProperty<CodexDescription> Identified { get; private set; }

		[field: SerializeField]
		public Text Header { get; private set; }

		[field: SerializeField]
		public Text Description { get; private set; }

		[field: SerializeField]
		public CodexTip[] Tips { get; private set; }

		[field: SerializeField]
		public bool IsMandatory { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
