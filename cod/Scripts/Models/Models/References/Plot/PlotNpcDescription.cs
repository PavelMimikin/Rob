using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Location.LocationTraders;
using Models.References.Trader;

namespace Models.References.Plot
{
	public class PlotNpcDescription
	{
		[CompilerGenerated]
		private readonly NPCDescription _003CNpcDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TraderInventoryDescription _003CTraderInventory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		public NPCDescription NpcDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcDescription_003Ek__BackingField;
			}
		}

		public TraderInventoryDescription TraderInventory
		{
			[CompilerGenerated]
			get
			{
				return _003CTraderInventory_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public PlotNpcDescription(NPCDescription npcDescription, TraderInventoryDescription traderInventory, Vector3 position, Quaternion orientation)
		{
		}
	}
}
