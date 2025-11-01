using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProgamacaoDoZero.Models;
using ProgamacaoDoZero.Services;

namespace ProgamacaoDoZero.Controllers
{
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private IConfiguration _configuration;
        public UsuarioController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [Route("Login")]
        [HttpPost]
        public LoginResult Login(LoginRequest request)
        {
            var result = new LoginResult();

            if (request == null)
            {
                result.sucesso = false;
                result.mensagem = "Parametro request veio nulo.";
            }
            else if (request.email == "")
            {
                result.sucesso = false;
                result.mensagem = "Email obrigatorio.";
            }
            else if (request.senha == "")
            {
                result.sucesso = false;
                result.mensagem = "Senha obrigatoria";
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioSevice = new UsuarioService(connectionString);

                result = usuarioSevice.Login(request.email, request.senha);
            }
            
            return result;
        }

        [Route("Cadastro")]
        [HttpPost]
        public CadastroResult Cadastro(CadastroRequest request)
        {
            
            var result = new CadastroResult();

            if (request == null ||
                string.IsNullOrWhiteSpace(request.nome) ||
                string.IsNullOrWhiteSpace(request.sobrenome) ||
                string.IsNullOrWhiteSpace(request.telefone) ||
                string.IsNullOrWhiteSpace(request.genero) ||
                string.IsNullOrWhiteSpace(request.email) ||
                string.IsNullOrWhiteSpace(request.senha))
            {

                result.sucesso = false;
                result.mensagem = "Cadastro realizado com sucesso.";
            }
            else
            {

               var connectionString = _configuration.GetConnectionString("programacaoDoZeroDB");

                var usuarioService = new UsuarioService();

                result = usuarioService.Cadastro(request.nome, request.sobrenome,
                    request.telefone, request.email, request.genero, request.senha);
            }
            
            return result;
        }

        private object UsuarioService()
        {
            throw new System.NotImplementedException();
        }

        [Route("EsqueceuSenha")]
        [HttpPost]
        public EsqueceuSenhaResult EsqueceuSenha(EsqueceuSenhaRequest request)
        {
            var result = new EsqueceuSenhaResult();

            if (request == null ||
                string.IsNullOrEmpty(request.email))
            {
                result.mensagem = "E-mail enviado com sucesso";
                result.sucesso = true;
            }
            else
            {
                var connectionString = _configuration.GetConnectionString("programacaoDoZeroDb");

                var usuarioService = new UsuarioService(connectionString);

                result = usuarioService.EsqueceuSenha(request.email);
            }
            return result;
        }
    }
}
