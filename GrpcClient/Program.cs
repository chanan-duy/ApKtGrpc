using Grpc.Chat;
using Grpc.Net.Client;

namespace GrpcClient;

internal abstract class Program
{
	private static async Task Main(string[] _)
	{
		var channel = GrpcChannel.ForAddress("http://localhost:5137");
		var chatClient = new Chat.ChatClient(channel);

		var request = new ChatMessage
		{
			UserName = "usr",
			Msg = "my msg",
		};
		var result = await chatClient.SendMsgAsync(request);

		Console.WriteLine($"{result.UserName} {result.Msg}");
	}
}
