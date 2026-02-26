namespace GrpcClient;

internal abstract class Program
{
	private static async Task Main(string[] _)
	{
		await Logic.RunAsync();
	}
}
