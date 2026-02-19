namespace ContainRs.WebApp.Models.Responses
{
    public record ClienteResponse
    {
        public string Id { get; }
        public string Nome { get; }
        public string Email { get; }

        public ClienteResponse(string id, string nome, string email)
        {
            Id = id;
            Nome = nome;
            Email = email;
        }
    }
}
