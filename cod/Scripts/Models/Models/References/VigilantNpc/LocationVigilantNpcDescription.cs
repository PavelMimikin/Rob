using System;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using References.Attributes;

namespace Models.References.VigilantNpc
{
	[BinarySerializable]
	public class LocationVigilantNpcDescription
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<VigilantNpcDescription> _003CDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly OBB[] _003CZoneObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsCashWithdrawalNpc_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Func<VigilantNpcDescription> DescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionFunc_003Ek__BackingField;
			}
		}

		public VigilantNpcDescription Description
		{
			get
			{
				return null;
			}
		}

		public OBB[] ZoneObbs
		{
			[CompilerGenerated]
			get
			{
				return _003CZoneObbs_003Ek__BackingField;
			}
		}

		public bool IsCashWithdrawalNpc
		{
			[CompilerGenerated]
			get
			{
				return _003CIsCashWithdrawalNpc_003Ek__BackingField;
			}
		}

		public LocationVigilantNpcDescription(int entityId, Func<VigilantNpcDescription> descriptionFunc, OBB[] zoneObbs, bool isCashWithdrawalNpc)
		{
		}

		public static LocationVigilantNpcDescription New(int entityId, VigilantNpcDescription description, OBB[] zoneObbs, bool isCashWithdrawalNpc)
		{
			return null;
		}
	}
}
