using UnityEngine;

namespace Game.Battle.Use
{
	public class UseHintViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private string _alarm;

		[SerializeField]
		private string _lockpick;

		[SerializeField]
		private string _money;

		[SerializeField]
		private string _loupe;

		[SerializeField]
		private string _drill;

		[SerializeField]
		private string _repair;

		[SerializeField]
		private string _key;

		[SerializeField]
		private string _breach;

		[SerializeField]
		private string _breachTrunk;

		[SerializeField]
		private string _breachStorage;

		[SerializeField]
		private string _raid;

		[SerializeField]
		private string _copSalary;

		[SerializeField]
		private string _armor;

		[SerializeField]
		private string _cop;

		[SerializeField]
		private string _talk;

		[SerializeField]
		private string _shop;

		[SerializeField]
		private string _stopTalking;

		[SerializeField]
		private string _back;

		[SerializeField]
		private string _head;

		[SerializeField]
		private string _list;

		[SerializeField]
		private string _cash;

		[SerializeField]
		private string _moneyExchange;

		[SerializeField]
		private string _hashTag;

		[SerializeField]
		private string _personalRepositoryTag;

		[SerializeField]
		private string _policeBadgeRepositoryTag;

		[SerializeField]
		private string _bankManager;

		[SerializeField]
		private string _handcuff;

		[SerializeField]
		private string _debt;

		[SerializeField]
		private string _rename;

		[SerializeField]
		private string _supplies;

		public string Alarm { get; private set; }

		public string Lockpick { get; private set; }

		public string Money { get; private set; }

		public string Loupe { get; private set; }

		public string Drill { get; private set; }

		public string Repair { get; private set; }

		public string Key { get; private set; }

		public string Breach { get; private set; }

		public string BreachTrunk { get; private set; }

		public string BreachStorage { get; private set; }

		public string Raid { get; private set; }

		public string CopSalary { get; private set; }

		public string Armor { get; private set; }

		public string Cop { get; private set; }

		public string Talk { get; private set; }

		public string Shop { get; private set; }

		public string StopTalking { get; private set; }

		public string Back { get; private set; }

		public string Head { get; private set; }

		public string List { get; private set; }

		public string Cash { get; private set; }

		public string MoneyExchange { get; private set; }

		public string HashTag { get; private set; }

		public string PersonalRepositoryTag { get; private set; }

		public string PoliceBadgeRepositoryTag { get; private set; }

		public string BankManager { get; private set; }

		public string Handcuff { get; private set; }

		public string Debt { get; private set; }

		public string Rename { get; private set; }

		public string Supplies { get; private set; }

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}
	}
}
