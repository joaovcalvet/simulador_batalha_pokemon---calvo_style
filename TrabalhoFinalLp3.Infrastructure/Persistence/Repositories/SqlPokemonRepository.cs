using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Application.Errors;
using TrabalhoFinalLp3.Domain;
using TrabalhoFinalLp3.Infrastructure.Persistence;

namespace TrabalhoFinalLp3.Infrastructure.Persistence.Repositories
{
    public sealed class SqlPokemonRepository : IPokemonRepository
    {
        private readonly LocalDbConnectionFactory connectionFactory;

        public SqlPokemonRepository(LocalDbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public IReadOnlyList<Pokemon> GetAll()
        {
            return Execute("listar Pokémon", connection =>
            {
                var pokemon = new List<Pokemon>();
                using (SqlCommand command = new SqlCommand("SELECT * FROM Pokemon", connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        pokemon.Add(MapPokemon(reader));
                }
                return (IReadOnlyList<Pokemon>)pokemon;
            });
        }

        public Pokemon FindByName(string name)
        {
            return Execute("buscar Pokémon", connection =>
            {
                using (SqlCommand command = new SqlCommand("SELECT * FROM Pokemon WHERE Nome = @name", connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name ?? string.Empty;
                    using (SqlDataReader reader = command.ExecuteReader())
                        return reader.Read() ? MapPokemon(reader) : null;
                }
            });
        }

        public IReadOnlyList<Move> GetAvailableMoves(Pokemon pokemon)
        {
            if (pokemon == null)
                throw new ArgumentNullException(nameof(pokemon));

            return Execute("listar habilidades disponíveis", connection =>
            {
                const string query = "SELECT * FROM Habilidades " +
                    "WHERE PoksID LIKE @idContains " +
                    "OR PoksID LIKE @idSuffix " +
                    "OR PoksID LIKE @idPrefix " +
                    "OR Tipo = @primaryType " +
                    "OR Tipo = @secondaryType";

                var moves = new List<Move>();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    string id = pokemon.Id.ToString();
                    command.Parameters.Add("@idContains", SqlDbType.NVarChar).Value = "%" + id + "%";
                    command.Parameters.Add("@idSuffix", SqlDbType.NVarChar).Value = "%" + id;
                    command.Parameters.Add("@idPrefix", SqlDbType.NVarChar).Value = id + "%";
                    command.Parameters.Add("@primaryType", SqlDbType.NVarChar).Value = pokemon.PrimaryType ?? string.Empty;
                    command.Parameters.Add("@secondaryType", SqlDbType.NVarChar).Value = pokemon.SecondaryType ?? string.Empty;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            moves.Add(MapMove(reader));
                    }
                }
                return (IReadOnlyList<Move>)moves;
            });
        }

        public Move FindMoveByName(string name)
        {
            return Execute("buscar habilidade", connection =>
            {
                using (SqlCommand command = new SqlCommand("SELECT * FROM Habilidades WHERE Nome = @name", connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar).Value = name ?? string.Empty;
                    using (SqlDataReader reader = command.ExecuteReader())
                        return reader.Read() ? MapMove(reader) : null;
                }
            });
        }

        private T Execute<T>(string operation, Func<SqlConnection, T> query)
        {
            try
            {
                using (SqlConnection connection = connectionFactory.CreateConnection())
                {
                    connection.Open();
                    return query(connection);
                }
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new DataAccessException(operation, exception);
            }
        }

        private static Pokemon MapPokemon(IDataRecord record)
        {
            return new Pokemon
            {
                Id = Convert.ToInt32(record["ID"]),
                Name = record["Nome"].ToString(),
                PrimaryType = record["Tipo"].ToString(),
                SecondaryType = record["Tipo2"].ToString(),
                ImagePath = record["Foto"].ToString(),
                CryPath = record["Audio"].ToString(),
                BaseHp = Convert.ToInt32(record["Vida"]),
                BasePhysicalAttack = Convert.ToInt32(record["Dano"]),
                BaseSpecialAttack = Convert.ToInt32(record["DanoSp"]),
                BasePhysicalDefense = Convert.ToInt32(record["Defesa"]),
                BaseSpecialDefense = Convert.ToInt32(record["DefesaSp"]),
                BaseSpeed = Convert.ToInt32(record["Velocidade"])
            };
        }

        private static Move MapMove(IDataRecord record)
        {
            var move = new Move
            {
                Name = record["Nome"].ToString(),
                Description = record["Descricao"].ToString(),
                Type = record["Tipo"].ToString(),
                ImagePath = record["Foto"].ToString(),
                Category = Convert.ToInt32(record["Categoria"]),
                Power = Convert.ToInt32(record["Poder"]),
                Accuracy = Convert.ToInt32(record["Acerto"]),
                Priority = Convert.ToInt32(record["Prioridade"]),
                MaximumUses = Convert.ToInt32(record["Quantidade"])
            };
            move.RemainingUses = move.MaximumUses;

            if (move.Category == 0)
            {
                move.Effect = record["Efeito"].ToString();
                move.EffectMagnitude = record["EfetividadeEfeito"].ToString();
            }

            return move;
        }
    }
}
