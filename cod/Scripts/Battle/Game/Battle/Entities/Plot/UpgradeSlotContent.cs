using System;
using System.Runtime.CompilerServices;
using Core;
using Framework.Replication.EnumItem;
using Utils.UiState;

namespace Game.Battle.Entities.Plot
{
	[Serializable]
	public struct UpgradeSlotContent<TDescription> where TDescription : EnumItem
	{
		public IdentifiedProperty<TDescription> Slot
		{
			[IsReadOnly]
			get;
			private set; }

		public EnumStateElement<PlotUpgradeContentState> State
		{
			[IsReadOnly]
			get;
			private set; }
	}
}
