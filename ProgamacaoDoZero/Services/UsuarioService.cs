using ProgamacaoDoZero.Common;
using ProgamacaoDoZero.Entities;
using ProgamacaoDoZero.Models;
using ProgamacaoDoZero.Repositories;

namespace ProgamacaoDoZero.Services
{
    public class UsuarioService
    {
        private string _connectionString;

        public UsuarioService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public UsuarioService()
        {
        }

        public LoginResult Login(string email, string senha)
        {
            var result = new LoginResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario != null)
            {
                //usuario existe
                if (usuario.Senha == senha)
                {
                    //senha valida
                    result.sucesso = true;
                }
                else
                {
                    //senha invalida
                    result.sucesso = false;
                    result.mensagem = "Usuario ou senha invalidos";
                }
            }
            else
            {
                //usuario nao existe
                result.sucesso = false;
                result.mensagem = "Usuario ou senha invalidos";
            }
                   
            return result;
        }
        public CadastroResult Cadastro(string nome,
            string sobrenome,
            string telefone,
            string email,
            string genero,
            string senha)
        {
            var result = new CadastroResult();
            var usuarioRpository = new UsuarioRepository(_connectionString);
            var usuario = usuarioRpository.ObterUsuarioPorEmail(email);

            if (usuario != null)
            {
                //usuario ja existe
                result.sucesso = false;
                result.mensagem = "Usuario ja existe no sistema";
            }
            else
            {
                //usuario nao existe
                usuario = new Usuario();
                usuario.Nome = nome;
                usuario.Sobrenome = sobrenome;
                usuario.Telefone = telefone;
                usuario.Email = email;
                usuario.Genero = genero;
                usuario.Senha = senha;

                var insertReuslt = usuarioRpository.Inserir(usuario);

                if (insertReuslt > 0)
                {
                    //inseriu com sucesso
                    result.sucesso = true;
                }
                else
                {
                    //erro ao inserir
                    result.sucesso = false;
                    result.mensagem = "Erro ao inserir usuario.Tente novamente";
                }
            }
            return result;
        }
        public EsqueceuSenhaResult EsqueceuSenha(string email)
        {
            var result = new EsqueceuSenhaResult();

            var usuarioRepository = new UsuarioRepository(_connectionString);

            var usuario = usuarioRepository.ObterUsuarioPorEmail(email);

            if (usuario == null) 
            {
                //nao exite
                result.sucesso = false;
                result.mensagem = "Usuario nao existe para esse email";
            }
            else 
            {
                //usuario existe
                var emailSender = new EmailSender();
                var assunto = "Recuperacao de Senha";
                var corpo = "Sua senha " + usuario.Senha;

                emailSender.Enviar(assunto, corpo, usuario.Email);
            }

            return result;
        }
    }
}
