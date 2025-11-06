using GameStore.Api.Data;
using GameStore.Api.Data.Migrations;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);


var conString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddSqlite<GameStoreContext>(conString);


var app = builder.Build();


app.MapGamesEndpoints();

app.MapGenresEndpoints();


await app.MigrateDbAsync();


app.Run();
