using System;
using System.Threading.Tasks;
using Framework.Core.Either;
using Framework.Core.Maybe;

namespace Game.Global.PlayerPrefsFile
{
	public interface IFileStorage
	{
		bool Exist();

		Maybe<Exception> Delete();

		Task<IEither<Exception, byte[]>> Read();

		Task<Maybe<Exception>> Write(byte[] value);
	}
}
