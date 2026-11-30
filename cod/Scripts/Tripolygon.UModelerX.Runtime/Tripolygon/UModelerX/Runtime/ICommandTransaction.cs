namespace Tripolygon.UModelerX.Runtime
{
	public interface ICommandTransaction
	{
		bool IsModified { get; }

		void Commit();

		void Rollback();
	}
}
