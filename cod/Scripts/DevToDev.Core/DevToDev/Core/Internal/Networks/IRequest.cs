using System.Threading.Tasks;

namespace DevToDev.Core.Internal.Networks
{
	internal interface IRequest
	{
		Task<Response> Send();
	}
}
