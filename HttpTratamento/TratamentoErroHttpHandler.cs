
using System.Net;


namespace AplicativoDeTarefas.HttpTratamento
{
    public class TratamentoErroHttpHandler : DelegatingHandler
    {
        #region Resumo
        /*
         * No .NET MAUI (e no ecossistema .NET em geral), um DelegatingHandler é
         * uma classe usada para interceptar, modificar ou monitorar requisições e respostas HTTP feitas pelo HttpClient.
           Ele funciona como um middleware para requisições que saem do seu aplicativo (semelhante aos Interceptors do
           Axios no JavaScript ou do Retrofit/OkHttp no Android).
            Como ele funciona?
            Quando você faz uma chamada HTTP, o DelegatingHandler entra no meio do caminho:

            Na ida (Request): Ele intercepta a requisição antes de ela sair para a internet. Você pode adicionar cabeçalhos (como tokens de autenticação), registrar logs ou alterar a URL.

            Passa adiante: Ele chama await base.SendAsync(request, cancellationToken), que envia a requisição para o próximo handler da fila (ou diretamente para a rede).

            Na volta (Response): Ele recebe a resposta do servidor antes de entregá-la ao seu código. Aqui você pode tratar erros globais (como renovar um token expirado ao receber um erro 401 Unauthorized) ou medir o tempo de resposta.
         */
        #endregion

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var resposta = await base.SendAsync(request, cancellationToken);
                if(resposta.IsSuccessStatusCode)
                {
                    return resposta;
                }

                var mensagemErro = await resposta.Content.ReadAsStringAsync(cancellationToken);
                string mensagem = resposta.StatusCode switch
                {
                    HttpStatusCode.BadRequest => mensagemErro,
                    HttpStatusCode.NotFound => mensagemErro,
                    HttpStatusCode.InternalServerError => mensagemErro
                };

                throw new ApiException(mensagem, (int)resposta.StatusCode);
            }
            catch(TimeoutException ex)
            {
                throw new Exception("Ops , Estamos com um Problema \n Tente novamente mais tarde");
            }
            catch(ApiException)
            {
                throw;
            }
            catch(TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                throw new ApiException("Tempo esgotado ao conectar com o servidor", null, ex);
            }
            catch(HttpRequestException ex)
            {
                throw new ApiException("Não foi possivel conectar ao servidor. Verifique sua rede", null, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Ops , Servidor indisponivel \nTente novamente mais tarde");
            }

        }
    }
}
