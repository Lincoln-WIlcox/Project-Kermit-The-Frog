using ProjectKermitTheFrog;
using ProjectKermitTheFrog.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Frontend",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    );
});

builder.Services.AddSingleton<IRoomManager, RoomManager>();
builder.Services.AddSingleton<IRoomManagerNotifier, RoomManagerNotifier<ChatHub, IGameClient>>();
builder.Services.AddSingleton<IRoomFactory, RoomFactory>();
builder.Services.AddSingleton<IRoomNotifier, RoomNotifier<ChatHub, IGameClient>>();
builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("Frontend");

app.MapHub<ChatHub>("/chat");

app.Run();
