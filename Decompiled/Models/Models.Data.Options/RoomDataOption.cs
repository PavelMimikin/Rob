using Models.Utils.Data.Option;

namespace Models.Data.Options;

public class RoomDataOption : Option
{
	private static readonly global::Models.Utils.Data.Option.Options _options;

	public static RoomDataOption Database { get; }

	public static RoomDataOption Client { get; }

	public static RoomDataOption Any { get; }

	private RoomDataOption(byte value)
		: base(0)
	{
	}
}
