using Framework.Replication.Data.Primitive;
using Models.References.Battle;
using Models.References.Cop;

namespace Models.Messages
{
	public class CitizenToCopMessage : CopChangeRoleMessage
	{
		private readonly IPrimitiveData<CopPresetDescription> _copPreset;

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

		public CitizenToCopMessage(CopPresetDescription copPreset)
		{
		}

		public CitizenToCopMessage()
		{
		}
	}
}
