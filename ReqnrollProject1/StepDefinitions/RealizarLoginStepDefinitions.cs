using System;
using Reqnroll;
using ReqnrollProject1.Maps;
using RestSharp;

namespace ReqnrollProject1.StepDefinitions
{
    [Binding]
    public class RealizarLoginStepDefinitions
    {
        private readonly ScenarioContext _context;

        public RealizarLoginStepDefinitions(ScenarioContext context)
        {
            _context = context;
        }

        [Given("que tenha um payload valido da API de Login")]
        public void GivenQueTenhaUmPayloadValidoDaAPIDeLogin()
        {
            LoginMap.InitLogin();
        }

        [When("envio uma requisicao do tipo POST de Login")]
        public void WhenEnvioUmaRequisicaoDoTipoPOSTDeLogin()
        {
            var client = new RestClient("http://guioliveira.lan:8080/");
            var request = new RestRequest("auth", Method.Post);
            request.AddJsonBody(LoginMap.GetLogin());

            var response = client.Execute(request);
            _context["response"] = response; // Salva o response no contexto do cenário
        }

        [Then("armazeno o token que recebo do response de Login")]
        public void ThenArmazenoOTokenQueReceboDoResponseDeLogin()
        {
            var response = _context.Get<RestResponse>("response");
            var json = System.Text.Json.JsonDocument.Parse(response.Content);
            LoginMap.token = json.RootElement.GetProperty("token").GetString();
        }

        [Given("que tenha um payload da API de login com as seguintes informacoes")]
        public void GivenQueTenhaUmPayloadDaAPIDeLoginComAsSeguintesInformacoes(Table table)
        {
            LoginMap.InitLogin();
            foreach (var row in table.Rows)
            {
                var key = row["email"] != null ? "email" : "senha";
                LoginMap.GetLogin()[key] = row[key];
            }
        }
    }
}