using IFF.Client;
using GameCore;
using GameCore.Core;
using GameCore.Model;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Blazored.LocalStorage;


var builder = WebAssemblyHostBuilder.CreateDefault(args);

// the game: IFFEmpty (game class for the framework, game specific parts of the UI)
IFGame.Register();
GameUI.Extension = new IFFEmpty.Client.EmptyGameUI();

builder.Services.AddBlazoredLocalStorage();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
GlobalSpecs.HttpClientLS = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };

// only one registration for UIServices - scoped (IJSRuntime is scoped in WASM)
builder.Services.AddScoped<UIServices>();

// GlobalSpecs stays singleton
builder.Services.AddSingleton<IGlobalSpecs, GlobalSpecs>();

await builder.Build().RunAsync();
