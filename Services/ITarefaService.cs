using AplicativoDeTarefas.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AplicativoDeTarefas.Services
{
    public interface ITarefaService
    {
        Task<List<TarefaDto>> BuscarTarefasUsuarioLogado(int id);
        Task<TarefaSelecionadaDto> BuscarPorId(int id);
        Task CriarTarefa(TarefaDto tarefa);
        Task DeletarTarefa(int id);
        Task<TarefaDto> EditarTarefa(TarefaDto tarefaDto);
        Task<List<TarefaDto>> BuscarPorStatus(Status status);
        Task<ResulmoTarefasDto> BuscarResumoTarefa(int id);
    }
}
