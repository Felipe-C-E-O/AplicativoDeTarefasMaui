
using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Session;
using System.Net.Http.Json;

namespace AplicativoDeTarefas.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly HttpClient _httpCliente;
        private readonly ISessionService _sessionService;
        public TarefaService(HttpClient httpClient,ISessionService sessionService)
        {
            _httpCliente = httpClient;
            _sessionService = sessionService;
        }
        public async Task<TarefaSelecionadaDto> BuscarPorId(int id)
        {
            var tarefa = await _httpCliente.GetFromJsonAsync<TarefaSelecionadaDto>($"Tarefa/BuscarPorId/{id}");
            return tarefa;
        }

        public Task<List<TarefaDto>> BuscarPorStatus(Status status)
        {
            throw new NotImplementedException();
        }

        public async Task<List<TarefaDto>> BuscarTarefasUsuarioLogado(int id)
        {
            var tarefas = await _httpCliente.GetFromJsonAsync<List<TarefaDto>>($"Tarefa/BuscarPorUsuarioLogado5/{id}");
            return tarefas;
        }

        public async Task CriarTarefa(TarefaDto tarefa)
        {
            if (tarefa == null)
                return;
            var resposta = _httpCliente.PostAsJsonAsync("Tarefa/Criar", tarefa);
           
        }

        public Task DeletarTarefa(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TarefaDto> EditarTarefa(TarefaDto tarefaDto)
        {
            throw new NotImplementedException();
        }
        public async Task<ResulmoTarefasDto> BuscarResumoTarefa(int id)
        {
            var tarefas = await _httpCliente.GetFromJsonAsync<ResulmoTarefasDto>($"Tarefa/BuscarResulmoHoje/{id}");
            return tarefas;
        }

      
    }
}
