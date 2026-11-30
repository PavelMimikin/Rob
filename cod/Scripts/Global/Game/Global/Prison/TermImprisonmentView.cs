using UI;
using UnityEngine;

namespace Game.Global.Prison
{
	public class TermImprisonmentView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<int> TermImprisonmentText { get; private set; }
	}
}
