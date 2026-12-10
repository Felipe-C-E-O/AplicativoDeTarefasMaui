using AplicativoDeTarefas.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace AplicativoDeTarefas.Session
{
    public class SessionService : ISessionService
    {
        private const string ChaveSessao = "sessao_usuario_atual";
        public UsuarioSessao? UsuarioAtual { get; private set; }

        public bool EstaAutenticado => UsuarioAtual is not null && UsuarioAtual.Id > 0;

        public void EncerrarSessao()
        {
            UsuarioAtual = null;
            SecureStorage.Default.Remove(ChaveSessao);
        }

        public async Task<bool> RestaurarSessaoAsync()
        {
           try
           {
             string? json = await SecureStorage.Default.GetAsync(ChaveSessao);
                if (string.IsNullOrWhiteSpace(json))
                    return false;
                UsuarioAtual = JsonSerializer.Deserialize<UsuarioSessao>(json);
                return EstaAutenticado;
           }
           catch
           {
                EncerrarSessao();
                return false;
           }
        }

        public async Task SalvarSessaoAsync(UsuarioSessao usuario)
        {
            UsuarioAtual = usuario;
            try
            {
                string Json = JsonSerializer.Serialize(usuario);
                await SecureStorage.Default.SetAsync(ChaveSessao, Json);
            }
            catch
            {

            }
            
        }
    }
}
