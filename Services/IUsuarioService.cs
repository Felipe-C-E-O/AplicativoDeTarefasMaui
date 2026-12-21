using AplicativoDeTarefas.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AplicativoDeTarefas.Services
{
    public interface IUsuarioService
    {
        Task<bool> Login(string email, string senha);
        Task CriarUsuario(CriarUsuarioDto usuario);
        Task<List<UsuarioModel>> ObterTodosUsuarios();
    }
}
