using Grpc.Chat;
using Grpc.Net.Client;

namespace GrpcClient;

public static class Logic
{
	public static async Task RunAsync(CancellationToken ct = default)
	{
		var channel = GrpcChannel.ForAddress("http://localhost:5137");

		Console.WriteLine($"Trying to connect to {channel.Target} ...");
		await channel.ConnectAsync(ct);
		Console.WriteLine($"Connected to {channel.Target}");

		Console.Write(Environment.NewLine);

		var chatClient = new Chat.ChatClient(channel);

		var userName = "";
		while (string.IsNullOrWhiteSpace(userName))
		{
			Console.Write("Enter your username: ");
			userName = Console.ReadLine();
		}

		Console.Write(Environment.NewLine);

		{
			var pingRequest = new ChatMessage { UserName = userName, Msg = "ping" };

			PrettyPrintChatMessage(pingRequest);

			var echoPingResponse = await chatClient.SendMsgAsync(pingRequest, cancellationToken: ct);
			if (echoPingResponse is null)
			{
				Console.WriteLine("Received no ping echo, exiting...");
				return;
			}

			PrettyPrintChatMessage(echoPingResponse);
		}

		while (!ct.IsCancellationRequested)
		{
			Console.Write(Environment.NewLine);

			var msg = "";
			while (string.IsNullOrWhiteSpace(msg))
			{
				Console.Write("Enter message to send: ");
				msg = Console.ReadLine();
			}

			var request = new ChatMessage { UserName = userName, Msg = msg };

			PrettyPrintChatMessage(request);

			var response = await chatClient.SendMsgAsync(request, cancellationToken: ct);
			if (response is null)
			{
				Console.WriteLine("No response from server");
				continue;
			}

			PrettyPrintChatMessage(response);
		}
	}

	private static void PrettyPrintChatMessage(ChatMessage message)
	{
		Console.WriteLine($"{message.UserName}: {message.Msg}");
	}
}
