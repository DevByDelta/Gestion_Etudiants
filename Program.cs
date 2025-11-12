using Microsoft.Extensions.DependencyInjection;
using Views;
using Services;
using Services.Impl;
using Repository;
using Repository.Impl;

var services = new ServiceCollection();

services.AddSingleton<IEtudiantRepository, EtudiantRepository>();
services.AddSingleton<INoteRepository, NoteRepository>();
services.AddSingleton<IEtudiantService, EtudiantService>();
services.AddSingleton<INoteService, NoteService>();
services.AddTransient<ConsoleView>();

var provider = services.BuildServiceProvider();
var view = provider.GetRequiredService<ConsoleView>();
view.Run();
