namespace Tripolygon.UModelerX.Runtime
{
	public interface IExtraPoolBackup
	{
		void Clear();

		void SetPool(EdElemPool backupPool);

		EdElemPool GetPool();
	}
}
