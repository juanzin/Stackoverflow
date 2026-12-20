using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace stackoverflow_api.Presentation.Controllers
{
    [Route("api/stackoverflow")]
    [ApiController]
    public class StackoverflowController : ControllerBase
    {
        private readonly ILogger<StackoverflowController> _logger;
        public StackoverflowController(ILogger<StackoverflowController> logger)
        {
            _logger = logger;
        }

        // GET: api/<StackoverflowController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<StackoverflowController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<StackoverflowController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<StackoverflowController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<StackoverflowController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
