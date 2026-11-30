using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.HideObject;

namespace Models.ReferencesProject.Descriptions.HideObject
{
	public static class HideObjectDescriptions
	{
		private static readonly Enum<HideObjectDescription> _enum;

		[CompilerGenerated]
		private static readonly HideObjectDescription _003CBox0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HideObjectDescription _003CCupboardHide_01_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HideObjectDescription _003CCupboardHide_02_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HideObjectDescription _003CCupboardHide_03_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly HideObjectDescription _003CToilet_01_003Ek__BackingField;

		public static ReadOnlyEnum<HideObjectDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static HideObjectDescription Box0
		{
			[CompilerGenerated]
			get
			{
				return _003CBox0_003Ek__BackingField;
			}
		}

		public static HideObjectDescription CupboardHide_01
		{
			[CompilerGenerated]
			get
			{
				return _003CCupboardHide_01_003Ek__BackingField;
			}
		}

		public static HideObjectDescription CupboardHide_02
		{
			[CompilerGenerated]
			get
			{
				return _003CCupboardHide_02_003Ek__BackingField;
			}
		}

		public static HideObjectDescription CupboardHide_03
		{
			[CompilerGenerated]
			get
			{
				return _003CCupboardHide_03_003Ek__BackingField;
			}
		}

		public static HideObjectDescription Toilet_01
		{
			[CompilerGenerated]
			get
			{
				return _003CToilet_01_003Ek__BackingField;
			}
		}

		private static HideObjectDescription New(string id, long hideTime, long checkTime, Vector3 hideOutPosition, Vector3 hideInPosition)
		{
			return null;
		}
	}
}
