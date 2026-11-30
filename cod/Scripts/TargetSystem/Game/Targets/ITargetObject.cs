namespace Game.Targets
{
	public interface ITargetObject
	{
		TargetName TargetName { get; set; }

		TargetHintObject TargetHintObject { get; }
	}
}
