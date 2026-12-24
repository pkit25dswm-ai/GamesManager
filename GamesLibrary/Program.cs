using GamesLibrary.Services;
using GamesLibrary.UI;

var repository = new InMemoryGameRepository();
var idGenerator = new IdGenerator();
var factory = new GameFactory(idGenerator);
var libraryService = new GameLibraryService(repository, factory);
var validator = new InputValidator();
var menu = new ConsoleMenu(libraryService, validator);

menu.Run();
