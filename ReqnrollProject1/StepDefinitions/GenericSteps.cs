using System;
using NUnit.Framework;
using Reqnroll;
using RestSharp;

namespace ReqnrollProject1.StepDefinitions
{
    [Binding]
    internal class GenericSteps
    {
        private readonly ScenarioContext _context;

        public GenericSteps(ScenarioContext context)
        {
            _context = context;
        }

        [Then("valido que recebo status {int} no response")]
        public void ThenValidoQueReceboStatusNoResponse(int status)
        {
            var response = _context.Get<RestResponse>("response");
            Assert.AreEqual(status, (int)response.StatusCode, "Status code nao esperado");
        }
    }
}