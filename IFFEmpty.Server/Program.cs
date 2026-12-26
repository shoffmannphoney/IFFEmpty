using GameCore;
using IFF.Server;

// Start project of IFFEmpty: hosts the IFF server and the WASM client IFFEmpty.Client.
var builder = WebApplication.CreateBuilder(args);

// port configuration of the published app
#if !DEBUG
builder.WebHost.UseUrls("http://*:7192", "https://*:5422");
#endif

// the game (also for prerendering on the server): game class for the framework, game specific parts of the UI
IFGame.Register();
IFF.Client.GameUI.Extension = new IFFEmpty.Client.EmptyGameUI();

// IFF server; the client assembly is an additional routable assembly
builder.AddIffServer(typeof(IFFEmpty.Client.EmptyGameUI).Assembly);

var app = builder.Build();
app.UseIffServer();
app.Run();
