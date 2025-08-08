using System;
using Reqnroll;


namespace ReqnrollProject1.StepDefinitions
{
    [Binding]
    public class CRUDDeFilmeStepDefinitions
    {
        [Given("que tenha um tenha realizado o login com dados validos")]
        public void GivenQueTenhaUmTenhaRealizadoOLoginComDadosValidos()
        {
            
        }

        [Given("que tenha um payload de API filme")]
        public void GivenQueTenhaUmPayloadDeAPIFilme()
        {
            throw new PendingStepException();
        }

        [When("realizo uma requisicao POST de Filme")]
        public void WhenRealizoUmaRequisicaoPOSTDeFilme()
        {
            throw new PendingStepException();
        }

        [Then("valido que o status code {int} no response")]
        public void ThenValidoQueOStatusCodeNoResponse(int p0)
        {
            throw new PendingStepException();
        }

        [Then("valido que no campo {string} possua o valor {string}")]
        public void ThenValidoQueNoCampoPossuaOValor(string categoria, string comedia)
        {
            throw new PendingStepException();
        }

        [Then("armazena o id do filme no contexto")]
        public void ThenArmazenaOIdDoFilmeNoContexto()
        {
            throw new PendingStepException();
        }
    }
}
