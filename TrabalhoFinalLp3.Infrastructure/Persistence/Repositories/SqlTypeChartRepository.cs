using System;
using System.Data;
using System.Data.SqlClient;
using TrabalhoFinalLp3.Application.Contracts.Repositories;
using TrabalhoFinalLp3.Application.Errors;

namespace TrabalhoFinalLp3.Infrastructure.Persistence.Repositories
{
    public sealed class SqlTypeChartRepository : ITypeChartRepository
    {
        private readonly LocalDbConnectionFactory connectionFactory;

        public SqlTypeChartRepository(LocalDbConnectionFactory connectionFactory)
        {
            this.connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public TypeEffectivenessCounts GetRelationshipCounts(string attackType, string defenderType1, string defenderType2)
        {
            try
            {
                using (SqlConnection connection = connectionFactory.CreateConnection())
                {
                    connection.Open();
                    int attackTypeId = GetTypeId(connection, attackType, true);
                    int defenderType1Id = GetTypeId(connection, defenderType1, true);
                    int defenderType2Id = GetTypeId(connection, defenderType2, false);

                    return new TypeEffectivenessCounts(
                        CountRelations(connection, "Nulo", attackTypeId, defenderType1Id, defenderType2Id),
                        CountRelations(connection, "Perde", attackTypeId, defenderType1Id, defenderType2Id),
                        CountRelations(connection, "Vence", attackTypeId, defenderType1Id, defenderType2Id));
                }
            }
            catch (DataAccessException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new DataAccessException("consultar efetividade de tipos", exception);
            }
        }

        private static int GetTypeId(SqlConnection connection, string typeName, bool required)
        {
            using (SqlCommand command = new SqlCommand("SELECT ID FROM Tipos WHERE Nome = @name", connection))
            {
                command.Parameters.Add("@name", SqlDbType.NVarChar).Value = typeName ?? string.Empty;
                object value = command.ExecuteScalar();
                if (value == null || value == DBNull.Value)
                {
                    if (required)
                        throw new InvalidOperationException("O tipo consultado não existe no banco.");
                    return 0;
                }
                return Convert.ToInt32(value);
            }
        }

        private static int CountRelations(SqlConnection connection, string relationTable, int attackTypeId, int defenderType1Id, int defenderType2Id)
        {
            string query = "SELECT COUNT(*) FROM " + relationTable +
                " WHERE (Origem = @attackType AND Destino = @defenderType1)" +
                " OR (Origem = @attackType AND Destino = @defenderType2)";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@attackType", SqlDbType.Int).Value = attackTypeId;
                command.Parameters.Add("@defenderType1", SqlDbType.Int).Value = defenderType1Id;
                command.Parameters.Add("@defenderType2", SqlDbType.Int).Value = defenderType2Id;
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
