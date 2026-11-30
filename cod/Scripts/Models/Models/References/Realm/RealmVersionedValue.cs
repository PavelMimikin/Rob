using System.Runtime.CompilerServices;
using Models.Models.Realm;

namespace Models.References.Realm
{
	public class RealmVersionedValue<T> : IRealmVersionedValue
	{
		[CompilerGenerated]
		private readonly RealmVersion _003CRealmVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly T _003CValue_003Ek__BackingField;

		public RealmVersion RealmVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CRealmVersion_003Ek__BackingField;
			}
		}

		public T Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public RealmVersionedValue(RealmVersion realmVersion, T value)
		{
		}
	}
}
