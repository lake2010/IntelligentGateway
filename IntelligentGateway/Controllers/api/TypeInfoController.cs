using IntelligentGateway.Model;
using IntelligentGateway.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeInfoController : ControllerBase
    {
        [HttpPost]
        [Route("Delete")]
        public ResponseMessage Delete(TypeInfo t)
        {
            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.Delete(t);
        }
        [HttpPost]
        [Route("Insert")]
        public ResponseMessage Insert(TypeInfo t)
        {

            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.Insert(t);
        }
        [HttpPost]
        [Route("SelectAllByFilter")]
        public ResponseMessage SelectAllByFilter(TypeInfo t, int startindex, int endindex)
        {
            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.SelectAllByFilter(t, startindex, endindex);
        }
        [HttpPost]
        [Route("SelectAllData")]
        public ResponseMessage SelectAllData()
        {
            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.SelectAllData();
        }
        [HttpPost]
        [Route("SelectByFilter")]
        public ResponseMessage SelectByFilter(TypeInfo t)
        {
            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.SelectByFilter(t);
        }
        [HttpPost]
        [Route("SelectByKey")]
        public ResponseMessage SelectByKey(int Key)
        {
            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.SelectByKey(Key);
        }
        [HttpPost]
        [Route("Update")]
        public ResponseMessage Update(TypeInfo t)
        {
            DaServices<TypeInfo> services = new DaServices<TypeInfo>();
            return services.Update(t);
        }
    }
}
