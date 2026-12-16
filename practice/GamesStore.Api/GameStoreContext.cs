using System;
using Microsoft.EntityFrameworkCore;

namespace GamesStore.Api;


//Instead of writing a separate constructor method inside the class body, the constructor parameters are placed directly on the class declaration and forwarded straight to the base DbContext constructor.
//dbcontext is a class in the ef core  here the  class gamestorecontext is inheriting from the dbcontxt

public class GameStoreContext(DbContextOptions<GameStoreContext>options): DbContext(options)
{
   public DbSet<Game>Games =>Set<Game>();
   public DbSet<Genre>Genres=>Set<Genre>();
}
