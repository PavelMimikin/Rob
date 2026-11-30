using Models.References.Battle;
using Models.References.Cop;

namespace Models.Messages
{
	public class CopToCitizenMessage : CopChangeRoleMessage
	{
		public override PlayerRoleDescription RequiredRole
		{
			get
			{
				return null;
			}
		}

		public override CopPresetDescription CopPreset
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}
	}
}
