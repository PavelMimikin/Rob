using Kefir.InspectorAttributes;
using UI;
using UnityEngine;

namespace Game.Global.BattlePass
{
	public class BattlePassMoreRewardsView : MonoBehaviour
	{
		[field: SerializeField]
		[field: TooltipIcon("Число наград, не поместившихся в ряд: «+N»", null)]
		public TextLabel<int> Count { get; private set; }

		[field: SerializeField]
		[field: TooltipIcon("Клик по «+N» ведёт себя как клик по первой видимой награде", null)]
		public CompositeButtonView Button { get; private set; }
	}
}
