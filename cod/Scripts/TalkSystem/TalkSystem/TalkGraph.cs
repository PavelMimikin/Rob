using TalkSystem.TalkSystem.Runtime;
using UnityEngine;

namespace TalkSystem
{
	public class TalkGraph : ScriptableObject
	{
		[field: SerializeReference]
		public RuntimeNode Value { get; private set; }
	}
}
