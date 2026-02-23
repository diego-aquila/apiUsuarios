using apiUsuarios.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace apiUsuarios.Data
{
	//Configura o contexto do Entity Framework, que é a camada de acesso a dados da aplicação.
	// A herança de DbContext é fundamental para o funcionamento do Entity Framework,
	// pois fornece os métodos e propriedades necessários para interagir com o banco de dados.
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{ 
		}

		//Propriedade do tipo DbSet<Usuario> que representa a coleção de usuários no banco de dados.
		public DbSet<Usuario> Usuarios { get; set; }

	}
}
