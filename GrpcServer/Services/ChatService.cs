using Grpc.Chat;
using Grpc.Core;

namespace GrpcServer.Services;

public class ChatService(ILogger<ChatService> logger) : Chat.ChatBase
{
	public override Task<ChatMessage> SendMsg(ChatMessage request, ServerCallContext context)
	{
		logger.LogInformation("The message is received from {UserName}", request.UserName);

		return Task.FromResult(new ChatMessage
		{
			UserName = request.UserName,
			Msg = $"echo: {request.Msg}",
		});
	}
}
