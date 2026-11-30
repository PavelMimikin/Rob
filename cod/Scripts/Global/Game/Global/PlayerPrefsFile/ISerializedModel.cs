using Framework.Value.Values;

namespace Game.Global.PlayerPrefsFile
{
	public interface ISerializedModel
	{
		bool IsDirty { get; set; }

		bool IsInitialized { get; }

		string DebugName { get; }

		bool Deserialize(IValue value);

		IValue Serialize();

		void SetInitialized();
	}
}
