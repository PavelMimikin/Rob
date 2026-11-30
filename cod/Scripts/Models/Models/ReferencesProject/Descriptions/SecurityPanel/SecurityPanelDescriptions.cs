using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.SecurityPanel;

namespace Models.ReferencesProject.Descriptions.SecurityPanel
{
	public static class SecurityPanelDescriptions
	{
		private static readonly Enum<SecurityPanelDescription> _enum;

		[CompilerGenerated]
		private static readonly SecurityPanelDescription _003CPanel0_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SecurityPanelDescription _003CCamControl_01_003Ek__BackingField;

		public static ReadOnlyEnum<SecurityPanelDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SecurityPanelDescription Panel0
		{
			[CompilerGenerated]
			get
			{
				return _003CPanel0_003Ek__BackingField;
			}
		}

		public static SecurityPanelDescription CamControl_01
		{
			[CompilerGenerated]
			get
			{
				return _003CCamControl_01_003Ek__BackingField;
			}
		}

		private static SecurityPanelDescription New(string id, long repairTime, long hackTime)
		{
			return null;
		}
	}
}
