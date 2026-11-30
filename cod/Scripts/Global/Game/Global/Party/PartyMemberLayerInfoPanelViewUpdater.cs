using Core.Updater;
using Framework.Core.Now;
using Game.Global.Codex;
using Game.Global.UI;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Inventory;
using UI;

namespace Game.Global.Party
{
	public class PartyMemberLayerInfoPanelViewUpdater : IUpdater
	{
		private readonly PartyMemberModel _memberModel;

		private readonly PartyModel _partyModel;

		private readonly PartyMemberPanelView _uiView;

		private readonly CodexBuffsViewDescriptions _buffsViewDescriptions;

		private readonly INow _now;

		private readonly PercentBuffView _buffView;

		private CodexBuffsDescription _activeStatus;

		private bool _isCriticalHealth;

		private bool _isInstantlyChangeHp;

		private int _oldArmorSegments;

		private int _oldHp;

		private int _oldArmorAmount;

		private HealthBarView.HealthState _healthState;

		public PartyMemberLayerInfoPanelViewUpdater(PartyMemberModel memberModel, PartyMemberPanelView uiView, PartyModel partyModel, CodexBuffsViewDescriptions buffsViewDescriptions, INow now)
		{
		}

		public void Update()
		{
		}

		private void UpdateHpArmor()
		{
		}

		private void UpdateHpArmorByCharacter(IMemberBattleDataModel characterInfo)
		{
		}

		private void DisableHpArmor()
		{
		}

		private void UpdateStatus()
		{
		}

		private void SetProgress(long duration, long endTs, bool isIncrease, PercentBuffView.ProgressState state)
		{
		}

		private void HideProgress()
		{
		}

		private void UpdateStateIcon(CodexBuffsDescription activeStatus)
		{
		}

		private void UpdateArmor(int armorAmount, InventoryItemDescription armorItem, PlayerRoleDescription playerRoleDescription)
		{
		}

		private void UpdateHealth(IMemberBattleDataModel characterInfo, int health, BattleCharacterConfig battleCharacterConfig)
		{
		}

		private float GetHealthRatio(int health, IMemberBattleDataModel characterInfo, int maxHealth)
		{
			return 0f;
		}
	}
}
