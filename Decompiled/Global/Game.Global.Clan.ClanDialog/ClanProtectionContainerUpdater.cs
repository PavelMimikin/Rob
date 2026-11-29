using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Sectors;
using Game.UI;
using Models.Models.Realm;
using Models.References.ClanBattle;
using Models.References.Realm;

namespace Game.Global.Clan.ClanDialog;

public class ClanProtectionContainerUpdater : IUpdater
{
	private static readonly float _profitPeriodsPerHour;

	private readonly ClanModel _clanModel;

	private readonly RealmVersion _realmVersion;

	private readonly ClanDialogModel _dialogModel;

	private readonly INow _now;

	private readonly ClanProtectionContainerView _view;

	private readonly IComponentInstantiateContent<ClanProtectionLineView> _protectionLineView;

	private readonly ClickableItemsModel<EnumValue<ClanConquestObjectTypeDescription>> _protectionsClickableModel;

	private readonly ClickableItemsModel<EnumValue<SectorDescription>> _protectionsSectorsClickableModel;

	private readonly ClanConquestObjectTypeViewDescriptions _clanConquestObjectTypeViewDescriptions;

	private readonly ClanBattleCompetitorsTeamsSizeViewDescriptions _clanBattleCompetitorsTeamsSizeViewDescriptions;

	private readonly SectorsViewDescription _sectorsViewDescription;

	private readonly LocationNameViewDescriptions _locationNameViewDescriptions;

	private readonly List<(EnumValue<ClanConquestObjectTypeDescription> description, IDisposableContent<ClanProtectionLineView> content)> _linesObjects;

	private readonly List<(EnumValue<SectorDescription> description, IDisposableContent<ClanProtectionLineView> content)> _linesSectors;

	public ClanProtectionContainerUpdater(ClanModel clanModel, ClanDialogModel dialogModel, INow now, ClanProtectionContainerView view, IComponentInstantiateContent<ClanProtectionLineView> protectionLineView, ClickableItemsModel<EnumValue<ClanConquestObjectTypeDescription>> protectionsClickableModel, IRegisterDisposable registerDisposable, ClickableItemsModel<EnumValue<SectorDescription>> protectionsSectorsClickableModel, GlobalScreenContent globalScreenContent, RealmVersion realmVersion)
	{
	}

	public void Update()
	{
	}

	private bool IsBattlePhase(ClanBattleAppointmentModel appointment, long now, ClanBattleAuctionPeriodConfig clanBattleAuctionPeriodConfig)
	{
		return false;
	}

	private void Reorder()
	{
	}

	private void UpdateTopPanel()
	{
	}
}
