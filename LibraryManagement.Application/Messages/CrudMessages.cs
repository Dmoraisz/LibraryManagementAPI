namespace LibraryManagement.Application.Messages
{
    public static class CrudMessages
    {

            public const string NotFound = "Registro Não encontrado.";
            public const string InvalidId = "Id inválido.";
            public const string AlreadyExists = "Já existe um registro com o mesmo identificador.";
            public const string Deleted = "Removido com sucesso.";
            public const string Created = "Cadastrado com sucesso.";
            public const string Updated = "Atualizado com sucesso.";
            public const string InternalError = "Erro inesperado ao processar a solicitação.";
            public const string HasReferences = "Este registro não pode ser deletado pois possui referências associadas.";
    }
}
