using System;

namespace TrabalhoFinalLp3.Application.Errors
{
    public sealed class InvalidTeamSelectionException : Exception
    {
        public InvalidTeamSelectionException(string message) : base(message) { }
    }
}
