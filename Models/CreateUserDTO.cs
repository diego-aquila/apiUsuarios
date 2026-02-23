namespace apiUsuarios.Models
{
	public class CreateUserDTO
	{
		//DTO - Data Transfer Object -
		//é um padrão de design usado para transferir dados entre camadas ou sistemas.
		//Ele é usado para encapsular os dados que serão enviados ou recebidos,
		//facilitando a comunicação e a manutenção do código.
		public string Nome { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Senha { get; set; } = string.Empty;
		public string CPF { get; set; } = string.Empty;


	}
}
