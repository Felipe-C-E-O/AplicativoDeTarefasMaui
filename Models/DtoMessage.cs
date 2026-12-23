

namespace AplicativoDeTarefas.Models
{
    public class DtoMessage
    {
        public string Mensagem { get; set; }
        public  TipoAlerta TipoAlerta { get; set; }
    }
    public enum TipoAlerta
    {
        Erro,
        Sucesso
    }
}
