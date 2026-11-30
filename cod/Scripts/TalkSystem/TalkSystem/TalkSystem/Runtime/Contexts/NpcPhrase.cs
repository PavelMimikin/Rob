using System;
using UnityEngine;
using UnityEngine.Localization;

namespace TalkSystem.TalkSystem.Runtime.Contexts
{
	[Serializable]
	public class NpcPhrase
	{
		[field: SerializeField]
		public LocalizedString Text { get; private set; }

		[field: SerializeField]
		public ScriptableObject Sound { get; private set; }

		public NpcPhrase(LocalizedString text, ScriptableObject sound)
		{
		}
	}
}
