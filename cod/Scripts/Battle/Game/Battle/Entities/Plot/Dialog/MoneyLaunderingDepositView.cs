using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.Entities.Plot.Dialog
{
	[Serializable]
	public class MoneyLaunderingDepositView
	{
		[field: SerializeField]
		public CompositeButtonView PlusButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView MinusButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView TakeButton { get; private set; }

		[field: SerializeField]
		public Slider Slider { get; private set; }

		[field: SerializeField]
		public TextLabel<Money> LimitLabel { get; private set; }

		[field: SerializeField]
		public GameObject LimitLabelObject { get; private set; }

		[field: SerializeField]
		public GameObject LimitNullObject { get; private set; }

		[field: SerializeField]
		public TMP_InputField TakeCashLabel { get; private set; }

		public void SetLimitView(int limit)
		{
		}
	}
}
