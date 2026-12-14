using GamesStore.Api;
using GamesStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
//GET
List<GameDto> games = [
    new(1,"street","figth",2366M,new DateOnly(2020,1,1)),
    new(2,"dog fight","figth",2300M,new DateOnly(2020,1,1)),
    new(3,"plague tale","story",4266M,new DateOnly(2020,1,1))
];



//GEt /games
app.MapGet("/games", () => games);
const string GetGameEndpointName="GetGame";
//get games/1
app.MapGet("/game/{id}",(int id)=>games.Find(game=>game.Id==id))
.WithName(GetGameEndpointName);
//.WithName(string endpointName) gives this route a unique logical name ("GetGame") in ASP.NET Core's routing system.
//Why name it instead of hardcoding "/game/4"? If you later change the URL pattern (say from "/game/{id}" to "/api/v1/games/{id}"), any code that generates a link by route name automatically picks up the updated URL instead of breaking string concatenations.


//Post/games
app.MapPost("/games",((CreateGameDto newGame) =>
{
   GameDto game=new(games.Count+1,newGame.Name,newGame.Genre,newGame.Price,newGame.ReleaseDate);
    
    games.Add(game);
return Results.CreatedAtRoute(GetGameEndpointName,new {id=game.Id},game);
//Results is a static helper class in ASP.NET Core Minimal APIs that builds standardized HTTP result objects (IResult). Results.CreatedAtRoute creates a 201 Created response and computes the Location header dynamically from a named route: First argument (GetGameEndpointName — "GetGame"): Looks up the endpoint registered with that name (GET /game/{id}).
//Second argument (new { id = game.Id }): Supplies the route values needed to fill placeholders in that route template ({id} becomes game.Id, e.g., 4). Because {id} matches the property name id in the anonymous object new { id = game.Id }, ASP.NET Core generates the URL /game/4 (or full URL depending on request/host).
// //Third argument (game): Sets the response body (serialized as JSON) to the newly created GameDto object.

}));


//put /games/{id}
app.MapPut("/games/{id}",(int id,UpdateGameDto updatedgame)=>
{
 var index=games.FindIndex(game=>game.Id==id);
 games[index]=new GameDto(id,updatedgame.Name,updatedgame.Genre,updatedgame.Price,updatedgame.ReleaseDate); //List indexer accessing the slot at position index inside the games list and replacing the old GameDto reference with a new one.
// new GameDto(...) — Creates a new GameDto record instance (remembering that positional record properties are init-only/immutable, so we construct a new GameDto rather than mutating an existing one in place).
 return Results.NoContent();//Results.NoContent() — Builds an IResult representing HTTP 204 No Content, which is the standard REST status for a successful PUT update when you don't need to return a response body.

});

//delete 

app.MapDelete("/games/{id}",(int id) =>
{
   games.RemoveAll(game=>game.Id==id); 
   return Results.NoContent();
});

app.Run();
