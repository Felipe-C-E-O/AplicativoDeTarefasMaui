using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AplicativoDeTarefas.Models
{
    public class TarefaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public Status Status { get; set; } = Status.Pendente;
        public Prioridade Prioridade { get; set; } = Prioridade.Baixa;

        public DateTime DataLimite { get; set; }
        public int CriadorId { get; set; }
        public List<int> UsuariosIds { get; set; } = new();
        [JsonIgnore]
        public string PrimeiraLetra => Titulo.Substring(0, 1);
    }
    public enum Status
    {
        Pendente,
        Cancelada,
        Concluida
    }
    public enum Prioridade
    {
        Alta,
        Media,
        Baixa

    }
}
