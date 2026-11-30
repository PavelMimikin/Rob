namespace Tripolygon.UModelerX.Runtime
{
	public interface ICommand
	{
		bool IsUndo { get; set; }

		void Execute(UMXCommandContext commandContext);

		void Undo(UMXCommandContext commandContext);
	}
}
