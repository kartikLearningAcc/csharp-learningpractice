namespace GamesStore.Api.Dtos;
//like in java if we are creating the entity blue print we will do getter setter everyting but here the recor here in default int meaning it can be only read and data cannot be set or changed in record class or record A record can still have mutable properties or methods if you explicitly write them: Positional parameters become init-only by default, but inside a record body you can still declare a property with { get; set; } if you genuinely need mutability.
//at the first the data can be initialized with values hence whenever the new data comes it is created

public record class GameDetailsDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate

);