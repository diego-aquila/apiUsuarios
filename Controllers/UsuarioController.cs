using apiUsuarios.Data;
using apiUsuarios.Models;
using apiUsuarios.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apiUsuarios.Controllers
{
	//ApiController é uma annotation que indica que a classe é um controlador de API.
	[ApiController]
	//Route é uma annotation que define a rota para acessar os métodos do controlador. No caso, a rota será "Usuario".
	//[controller] - Significa que a rota será baseada no nome do controlador, ou seja, "Usuario" (sem o sufixo "Controller").
	[Route("[controller]")]

	//UsuarioController - Deve sempre ter o sufixo Controller para ser reconhecido como um controlador pelo framework ASP.NET Core.

	//Herdar ControllerBase - A classe ControllerBase é a classe base para controladores de API no ASP.NET Core.
	//Ela fornece métodos e propriedades úteis para lidar com solicitações HTTP e retornar respostas.
	public class UsuarioController : ControllerBase
	{
		//Injeção de dependência do AppDbContext para acessar o banco de dados.
		private readonly AppDbContext _appDbContext;
		public UsuarioController(AppDbContext appDbContext)
		{
			//O construtor recebe uma instância do AppDbContext, que é injetada pelo framework ASP.NET Core.
			_appDbContext = appDbContext;
		}

		//HttpGet é uma annotation que indica que o método GetAllAsync será acionado quando
		//uma solicitação HTTP GET for feita para a rota "Usuario/getAll".
		[HttpGet("getAll")]

		//Sufixo Async - Boa prática .Net

		//IActionResult é um tipo de retorno que representa o resultado de uma ação em um controlador.
		//Ele pode retornar diferentes tipos de respostas HTTP, como Ok, BadRequest, NotFound, etc.
		public async Task<IActionResult> GetAllAsync() {

			//Listando todos os usuarios do banco de dados usando o Entity Framework Core.
			List<Usuario> userList = await _appDbContext.Usuarios.ToListAsync();

			//Return OK - Status Code 200 - Solicitação bem-sucedida, e retorna a lista de usuários no corpo da resposta.
			return Ok(userList);


		}


		//HttpPost é uma annotation que indica que o método CreateUserAsync será acionado quando
		//uma solicitação HTTP POST for feita para a rota "Usuario/create".
		[HttpPost("create")]

		//CreateUserAsync - Método assíncrono para criar um novo usuário no banco de dados.
		//CreateUserDTO - Data Transfer Object (DTO) que representa os dados necessários para criar um usuário.
		public async Task<IActionResult> CreateUserAsync([FromBody] CreateUserDTO dadosUsuario ) {

			//ModelState.IsValid - Verifica se os dados recebidos no corpo da solicitação são
			//válidos de acordo com as regras de validação definidas no DTO.

			if (!ModelState.IsValid)
			{
				return BadRequest("Dados inválidos");
			}

			string senhaCriptografada = CryptoService.EncryptPassword(dadosUsuario.Senha);

			//Criando um novo objeto Usuario com os dados recebidos no corpo da solicitação.
			Usuario usuarioSalvar = new Usuario
			{
				Nome = dadosUsuario.Nome,
				Email = dadosUsuario.Email,
				Senha = senhaCriptografada ,
				CPF = dadosUsuario.CPF,
				
			};

			//Adicionando o novo usuário ao banco de dados usando o Entity Framework Core.
			// Add - Adiciona o 'objeto' Usuario ao contexto do banco de dados, marcando-o para inserção.
			_appDbContext.Usuarios.Add(usuarioSalvar);
			//SaveChangesAsync - Salva as alterações feitas no contexto do banco de dados de forma assíncrona.
			int result = await _appDbContext.SaveChangesAsync();

			//Verificando o resultado da operação de salvamento.
			//Se o resultado for maior que 0, significa que o usuário foi criado com sucesso.
			if (result > 0)
			{
				//Return OK - Status Code 200 - Solicitação bem-sucedida, e retorna uma mensagem de sucesso no corpo da resposta.
				return Ok("Usuário criado com sucesso");
			}

			//Se o resultado for 0 ou menor, significa que houve um erro ao criar o usuário, e retorna uma resposta de erro.
			return BadRequest("Erro ao criar usuário");

		}

		//HttpPost é uma annotation que indica que o método LoginAsync será acionado quando
		//uma solicitação HTTP POST for feita para a rota "Usuario/login".
		[HttpPost("login")]

		//[FromBody] - Indica que os dados de login serão recebidos no corpo da solicitação HTTP.
		public async Task<IActionResult> LoginAsync([FromBody] LoginDTO dadosLogin ) {

			//ModelState.IsValid - Verifica se os dados recebidos no corpo da solicitação são
			//válidos de acordo com as regras de validação definidas no DTO.
			if (!ModelState.IsValid) { 
			
				return BadRequest("Dados de login inválidos");

			}

			//FirstOrDefaultAsync - Método do Entity Framework Core que retorna o primeiro elemento de uma sequência que satisfaz uma
			//condição especificada ou um valor padrão se nenhum elemento for encontrado.
			Usuario? usuarioEncontrado = await _appDbContext.Usuarios.
				FirstOrDefaultAsync(usuario => usuario.Email == dadosLogin.Email );

			//Verificando se um usuário com o email fornecido foi encontrado no banco de dados.
			if (usuarioEncontrado == null) { 
				return NotFound("Usuário não encontrado");
			}
			//Verificando se a senha fornecida corresponde à senha do usuário encontrado no banco de dados.
			if (CryptoService.VerifyPassword(dadosLogin.Senha, usuarioEncontrado.Senha))
			{
				return Ok("Login realizado");
				
			}

			return Unauthorized("Dados de login incorretos");


		}



	}
}
