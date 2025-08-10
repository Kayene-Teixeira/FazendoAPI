using FazendoAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace FazendoAPI.Context
{
    public class AgendaContext : DbContext //operações para o banco de dados
    {
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options) // conexão com o banco, passando a configuração
        {

        }

        public  DbSet<Contato> Contatos { get; set; } //tabela de contatos
    }
}