using System;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Core.IO
{
	public interface IDirectory
	{
		IAwaiter<IEither<Exception, string[]>> GetFiles(string path);

		IAwaiter<IEither<Exception, Unit>> CreateDirectory(string path);
	}
}
