using Framework.Replication.Data;

namespace Models.Utils.Data.Option
{
	public abstract class OptionCompositeData<TOption> : CompositeData where TOption : Option
	{
		protected T OptionalAdd<T>(string key, T data, TOption fieldOption, TOption option) where T : IData
		{
			return default(T);
		}
	}
}
