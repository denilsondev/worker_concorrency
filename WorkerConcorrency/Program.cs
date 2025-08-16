using WorkerConcorrency;
using WorkerConcorrency.Repositories;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddScoped<IDadoRepository, DadoRepository>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
