using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Prueba.Application.Interfaces;
using Prueba.Domain.Entities;

namespace Prueba.Infrastructure.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly string _connectionString;

        public PersonaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
        }

        public async Task<IEnumerable<Persona>> GetAllAsync()
        {
            var personas = new List<Persona>();

            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_GetPersonas", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                personas.Add(new Persona
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Monto = reader.GetDecimal(2),
                    FechaRegistro = reader.GetDateTime(3)
                });
            }

            return personas;
        }

        public async Task<Persona?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_GetPersonaById", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Persona
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Monto = reader.GetDecimal(2),
                    FechaRegistro = reader.GetDateTime(3)
                };
            }

            return null;
        }

        public async Task<int> CreateAsync(Persona persona)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_CreatePersona", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Nombre", persona.Nombre);
            command.Parameters.AddWithValue("@Monto", persona.Monto);
            command.Parameters.AddWithValue("@FechaRegistro", persona.FechaRegistro);

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(Persona persona)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_UpdatePersona", connection)
            {
                CommandType = System.Data.CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Id", persona.Id);
            command.Parameters.AddWithValue("@Nombre", persona.Nombre);
            command.Parameters.AddWithValue("@Monto", persona.Monto);
            command.Parameters.AddWithValue("@FechaRegistro", persona.FechaRegistro);

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteScalarAsync();
            return Convert.ToInt32(rowsAffected) > 0;
        }
    }
}
