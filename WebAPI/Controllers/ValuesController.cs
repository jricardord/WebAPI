using Entities;
using System.Collections.Generic;
using System.Web.Http;

namespace WebAPI.Controllers
{
    [RoutePrefix("values")]
    public class ValuesController : ApiController
    {
        private readonly Service.Service _service;

        public ValuesController()
        {
            _service = new Service.Service(System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        }

        // GET api/values
        [HttpGet]
        [Route("Get")]
        public IEnumerable<Entities.Personas> Get()
        {
            return _service.GetAll();
        }

        // GET api/values/5
        [HttpGet]
        [Route("Get/{id}")]
        public Entities.Personas Get(int id)
        {
            return _service.GetById(id);
        }

        // POST api/values
        [HttpPost]
        [Route("Add")]
        public IHttpActionResult Create([FromBody] Personas persona)
        {
            var result = _service.Save(persona).Result;
            if (result)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        // PUT api/values/5
        [HttpPut]
        [Route("Update")]
        public IHttpActionResult Update([FromBody] Personas persona)
        {
            var result = _service.Update(persona).Result;
            if (result)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        // DELETE api/values/5
        [HttpDelete]
        [Route("Delete/{id}")]
        public IHttpActionResult Delete(int id)
        {
            var result = _service.Delete(id).Result;
            if (result)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
