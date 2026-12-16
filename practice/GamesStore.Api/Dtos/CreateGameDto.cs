using System.ComponentModel.DataAnnotations;

namespace GamesStore.Api.Dtos;

//like in java if we are creating the entity blue print we will do getter setter everyting but here the recor here in default int meaning it can be only read and data cannot be set or changed in record class or record A record can still have mutable properties or methods if you explicitly write them: Positional parameters become init-only by default, but inside a record body you can still declare a property with { get; set; } if you genuinely need mutability.
//at the first the data can be initialized with values hence whenever the new data comes it is created
public record CreateGameDto(
     // here te annotation required is used to make the variablew in the input validation required when an post api response is being generated
    // here the required is anannotaION whichis present in the class ​class System.ComponentModel.DataAnnotations.RequiredAttribute 
     //only including ther required is not enough form the validation to work we should register the validatrion service  such that validation should work
    //
    [Required][StringLength(50)] string Name, 
    [Range(1,50)] int GenreId,
    [Range(1,300)]decimal Price,
    DateOnly ReleaseDate

);