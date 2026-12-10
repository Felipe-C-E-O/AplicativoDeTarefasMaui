using AplicativoDeTarefas.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AplicativoDeTarefas.Session
{
    public interface ISessionService
    {
        UsuarioSessao? UsuarioAtual { get; }
        bool EstaAutenticado { get; }
        Task SalvarSessaoAsync(UsuarioSessao usuario);
        Task<bool> RestaurarSessaoAsync();
        void EncerrarSessao();
    }
}
