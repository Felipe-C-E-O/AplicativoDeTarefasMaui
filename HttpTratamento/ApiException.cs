
using System;
using System.Collections.Generic;
using System.Text;


namespace AplicativoDeTarefas.HttpTratamento
{
    public class ApiException : Exception
    {
        public int? StatusCode { get; }
        public string MensagemUsuario { get; }

        public ApiException(string mensagemUsuario ,int? statusCode = null,Exception? inner = null) : base(mensagemUsuario,inner)
        {
            MensagemUsuario = mensagemUsuario;
            StatusCode = statusCode;
        }
    }
}
