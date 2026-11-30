using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Cop;

namespace Models.Messages
{
	public class CopChangePresetMessage : Message
	{
		private readonly IPrimitiveData<CopPresetDescription> _preset;

		public CopPresetDescription Preset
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

		public CopChangePresetMessage(CopPresetDescription preset)
		{
		}

		public CopChangePresetMessage()
		{
		}
	}
}
