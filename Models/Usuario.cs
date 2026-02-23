
using System.ComponentModel.DataAnnotations;

namespace apiUsuarios.Models
{
	//Entidade construída para representar os usuários do sistema,
	//contendo propriedades como Id, Nome, Email, Senha, CPF e DataCriacao.
	//Entidade será criada no Banco de Dados.
	public class Usuario
	{
		[Key] // Annotation que especifica uma chave primária
		public int Id { get; set; }

		[Required(ErrorMessage ="Nome é um campo obrigatório")]
		[StringLength(100, MinimumLength = 3, 
			ErrorMessage ="O nome deve possuir de 3 a 100 caracteres")]
		public string Nome { get; set; } = string.Empty;

		[Required(ErrorMessage = "Email é um campo obrigatório")]
		[EmailAddress(ErrorMessage = "Email inválido")]
		public string Email { get; set; } = string.Empty;

		[Required(ErrorMessage = "Senha é um campo obrigatório")]
		[StringLength(100, MinimumLength = 6,
			ErrorMessage = "A deve possuir de 3 a 100 caracteres")]
		public string Senha { get; set; } = string.Empty;

		[Required(ErrorMessage = "CPF é um campo obrigatório")]
		[StringLength(11, ErrorMessage = "O CPF deve conter exatamente 11 caracteres.")]
		public string CPF { get; set; } = string.Empty;

		public DateTime DataCriacao { get; set; } = DateTime.Now;






	}
}
