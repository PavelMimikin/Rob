namespace Game.Battle.Settings
{
	public interface IChangeBuffer
	{
		bool IsDirty { get; }

		void Discard();

		void Apply();
	}
}
