using Grpc.Chat;
using Grpc.Core;

namespace GrpcServer.Services;

public class ChatService(ILogger<ChatService> logger) : Chat.ChatBase
{
	public override Task<ChatMessage> SendMsg(ChatMessage request, ServerCallContext context)
	{
		logger.LogInformation("Received '{Msg}' from '{UserName}'", request.Msg, request.UserName);

		return Task.FromResult(new ChatMessage
		{
			UserName = $"another {request.UserName}",
			Msg = $"(echo) {request.Msg}",
		});
	}
}
