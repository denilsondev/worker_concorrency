using MySql.Data.MySqlClient;
using WorkerConcorrency.Models;

namespace WorkerConcorrency.Repositories;

public class DadoRepository : IDadoRepository
{
    private readonly string _connectionString;

    public DadoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada.");
    }

    public async Task<List<DadoProcessamento>> BuscarDadosPendentesAsync(int limite)
    {
        var dados = new List<DadoProcessamento>();
        
        using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        
        // Query para buscar dados pendentes
        var query = @"
            SELECT id, descricao, status, data_criacao, data_processamento 
            FROM dados_processamento 
            WHERE status = 'pendente' 
            ORDER BY data_criacao ASC 
            LIMIT @limite";
            
        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@limite", limite);
        
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            dados.Add(new DadoProcessamento
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Descricao = reader.GetString(reader.GetOrdinal("descricao")),
                Status = Enum.Parse<StatusProcessamento>(reader.GetString(reader.GetOrdinal("status")), true),
                DataCriacao = reader.GetDateTime(reader.GetOrdinal("data_criacao")),
                DataProcessamento = reader.IsDBNull(reader.GetOrdinal("data_processamento")) ? null : reader.GetDateTime(reader.GetOrdinal("data_processamento"))
            });
        }
        
        return dados;
    }

    public async Task MarcarComoProcessadoAsync(int id)
    {
        using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var query = @"
            UPDATE dados_processamento 
            SET status = 'processado', data_processamento = @dataProcessamento 
            WHERE id = @id";
            
        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@dataProcessamento", DateTime.Now);
        
        await command.ExecuteNonQueryAsync();
    }

}
