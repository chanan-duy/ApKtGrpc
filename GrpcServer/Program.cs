using GrpcServer.Services;

namespace GrpcServer;

public abstract class Program
{
	public static async Task Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddGrpc();

		var app = builder.Build();

		app.MapGrpcService<ChatService>();
		app.MapGet("/", () => "grpc only");

		await app.RunAsync();
	}
}
