using Npgsql;
using Pgvector;

namespace InterviewTrainer.Api.Ai;

public record SearchHit(int RecordId, string Content);

public class VectorStore
{
    private readonly NpgsqlDataSource _db;

    public VectorStore(IConfiguration config)
    {
        var builder = new NpgsqlDataSourceBuilder(config.GetConnectionString("Rag"));
        builder.UseVector();
        _db = builder.Build();
    }

    public async Task SaveAsync(int recordId, string content, float[] vector)
    {
        await using var cmd = _db.CreateCommand(
            "INSERT INTO record_embeddings (record_id, content, embedding) " +
            "VALUES ($1, $2, $3) ON CONFLICT (record_id) " +
            "DO UPDATE SET content = $2, embedding = $3;");
        cmd.Parameters.AddWithValue(recordId);
        cmd.Parameters.AddWithValue(content);
        cmd.Parameters.AddWithValue(new Vector(vector));
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int recordId)
    {
        await using var cmd = _db.CreateCommand(
            "DELETE FROM record_embeddings WHERE record_id = $1;");
        cmd.Parameters.AddWithValue(recordId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<SearchHit>> SearchAsync(float[] question, int k = 3)
    {
        await using var cmd = _db.CreateCommand(
            "SELECT record_id, content FROM record_embeddings " +
            "ORDER BY embedding <=> $1 LIMIT $2;");
        cmd.Parameters.AddWithValue(new Vector(question));
        cmd.Parameters.AddWithValue(k);

        var results = new List<SearchHit>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new SearchHit(reader.GetInt32(0), reader.GetString(1)));
        }

        return results;
    }
}