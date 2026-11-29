using System;
using Core;
using Framework.Replication.EnumItem;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Entities.Plot;

[Serializable]
public struct UpgradeSlotContent<TDescription> where TDescription : EnumItem
{
	[field: SerializeField]
	public IdentifiedProperty<TDescription> Slot { get; private set; }

	[field: SerializeField]
	public EnumStateElement<PlotUpgradeContentState> State { get; private set; }
}
