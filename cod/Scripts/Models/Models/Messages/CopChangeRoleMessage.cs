using Framework.Ecs.Message;
using Models.References.Battle;
using Models.References.Cop;

namespace Models.Messages
{
	public abstract class CopChangeRoleMessage : Message
	{
		public abstract PlayerRoleDescription RequiredRole { get; }

		public abstract CopPresetDescription CopPreset { get; }
	}
}
