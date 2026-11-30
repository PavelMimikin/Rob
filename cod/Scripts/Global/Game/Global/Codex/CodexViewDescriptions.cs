using Core;
using Models.References;
using UI;
using UnityEngine;

namespace Game.Global.Codex
{
	public class CodexViewDescriptions : ViewDescriptions<CodexDescription, CodexViewDescription>
	{
		[field: SerializeField]
		public Text NewPageNotification { get; private set; }
	}
}
