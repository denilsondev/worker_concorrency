using WorkerConcorrency.Models;
using WorkerConcorrency.Repositories;

namespace WorkerConcorrency;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IDadoRepository _repository;

    public Worker(ILogger<Worker> logger, IDadoRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var dadosPendentes = await _repository.BuscarDadosPendentesAsync(10);
            if (dadosPendentes.Any())
            {
                foreach (var dado in dadosPendentes)
                {
                    // Simula o processamento do dado
                    _logger.LogInformation("Processando dado ID: {Id}, Descrição: {Descricao}", dado.Id, dado.Descricao);
                    await ProcessarDadoAsync(dado);
                }
            }
            else
            {
                _logger.LogInformation("Nenhum dado pendente encontrado.");

            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task ProcessarDadoAsync(DadoProcessamento dado)
    {
        _logger.LogInformation("Processando dado ID: {id}, Descrição: {descricao}", dado.Id, dado.Descricao);

        // Simular processamento (validação, chamadas de API, etc.)
        await Task.Delay(1000); // Simula trabalho

        // Marcar como processado
        await _repository.MarcarComoProcessadoAsync(dado.Id);

        _logger.LogInformation("Dado ID: {id} processado com sucesso", dado.Id);
    }
}
