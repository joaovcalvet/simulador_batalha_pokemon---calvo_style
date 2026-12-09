using System;

namespace TrabalhoFinalLp3.Application.Errors
{
    public sealed class EntityNotFoundException : Exception
    {
        public EntityNotFoundException(string entity, string key)
            : base(entity + " não encontrado: " + key)
        {
            Entity = entity;
            Key = key;
        }

        public string Entity { get; private set; }
        public string Key { get; private set; }
    }
}
