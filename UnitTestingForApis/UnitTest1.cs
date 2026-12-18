using Microsoft.AspNetCore.Mvc.Testing;

namespace UnitTestingForApis
{
    public class UnitTest1
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient client;
        public UnitTest1()
        {
            _factory = new WebApplicationFactory<Program>();
            client = _factory.CreateClient();
        }
        
        [Fact]
        public async Task Test1()
        {
            var response = await client.GetAsync("/api/Student/all");
            var statusCode = (int)response.StatusCode;
            Assert.Equal(200, statusCode);
        }
        [Fact]
        public async Task Test2()
        {
            var response = await client.GetAsync("/api/Student/byid/16");
            var statusCode = (int)response.StatusCode;
            Assert.Equal(200, statusCode);
        }
         [Fact]
        public async Task Test3()
        {
            var response = await client.GetAsync("/api/Student/byid/1656767");
            var statusCode = (int)response.StatusCode;
            Assert.Equal(204, statusCode);
        }
         [Fact]
        public async Task Test4()
        {
            var response = await client.GetAsync("/api/Student/allstudents");
            var statusCode = (int)response.StatusCode;
            Assert.Equal(404, statusCode);
        }
    }
}
