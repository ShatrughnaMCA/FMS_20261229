using NST.Noida.ERP.FMS.API.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NST.Noida.ERP.FMS.API.Challan.Controllers
{
    public class ValuesController : ApiController
    {
        // GET api/values
        
        private readonly IChallanRepository _challanRepository;
        public ValuesController(IChallanRepository challanRepository)
        {
            _challanRepository = challanRepository;
        }

        public IEnumerable<string> Get()
        {
            return null;
        }

        // GET api/values/5
        public string Get(int id)
        {
            return "unknown";
        }

        // POST api/values
        public void Post([FromBody]string value)
        {
        }

        // PUT api/values/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/values/5
        public void Delete(int id)
        {
        }
    }
}
