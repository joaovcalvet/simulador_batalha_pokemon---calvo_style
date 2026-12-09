using System;

namespace TrabalhoFinalLp3.Application.Errors
{
    public sealed class DataAccessException : Exception
    {
        public DataAccessException(string operation, Exception innerException)
            : base("Falha ao acessar os dados durante a operação: " + operation, innerException)
        {
            Operation = operation;
        }

        public string Operation { get; private set; }
    }
}
