using Models.Models.RealmInfoSource;

namespace Game.Global
{
	public interface IRealmInfoSourceModel
	{
		RealmInfoSource Sources { get; }

		bool IsReady(RealmInfoSource source);

		bool IsChanged(RealmInfoSource source);
	}
}
