using WorkerConcorrency.Models;

namespace WorkerConcorrency.Repositories;


public interface IDadoRepository
{
    Task<List<DadoProcessamento>> BuscarDadosPendentesAsync(int limite);
    Task MarcarComoProcessadoAsync(int id);
}