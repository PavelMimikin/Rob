using System;
using Core;
using Framework.Core.Identified;
using UI;
using UnityEngine;

namespace Game.Global.Codex
{
	public class CodexBuffsViewDescriptions : ViewDescriptions<CodexBuffsDescription, CodexBuffsViewDescriptions.CodexBuffsViewDescription>
	{
		[Serializable]
		public class CodexBuffsViewDescription : IIdentified
		{
			[field: SerializeField]
			public IdentifiedProperty<CodexBuffsDescription> Identified { get; private set; }

			[field: SerializeField]
			public Sprite Icon { get; private set; }

			[field: SerializeField]
			public Text Header { get; private set; }

			[field: SerializeField]
			public Text<string> Description { get; private set; }

			[field: SerializeField]
			public CodexTip[] Tips { get; private set; }

			public string Id
			{
				get
				{
					return null;
				}
			}
		}
	}
}
