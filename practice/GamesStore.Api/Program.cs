using GamesStore.Api;
using GamesStore.Api.Dtos;
using GamesStore.Api.Endpoints;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();/// registering the val;idation for the post api in the api dto we have putt the required annotation behid the variqable  so now if name is not being sent the 400 bad request will be sent to the user
//definingthe connection string for db
builder.AddGamesStoreDb();
    
var app = builder.Build();
app.MapGamesEndpoints(); // here we are registering the end points of the apploication and this class file contations all the end points of the application
app.MigrateDb();

app.Run();
