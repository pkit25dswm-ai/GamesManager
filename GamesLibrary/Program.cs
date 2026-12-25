using GamesLibrary.Algorithms;
using GamesLibrary.Models;
using GamesLibrary.Services;
using GamesLibrary.UI;

var repository = new InMemoryGameRepository();
var idGenerator = new IdGenerator();
var factory = new GameFactory(idGenerator);
var libraryService = new GameLibraryService(repository, factory);

var manualSort = new ManualMergeSortStrategy<Game>();
var builtInSort = new BuiltInSortStrategy<Game>();
var searchService = new GameSearchService(manualSort);

var validator = new InputValidator();
var menu = new ConsoleMenu(
    libraryService,
    validator,
    Console.Out,
    searchService,
    manualSort,
    builtInSort);

menu.Run();
