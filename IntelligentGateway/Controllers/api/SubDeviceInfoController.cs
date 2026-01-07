using IntelligentGateway.Model;
using IntelligentGateway.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubDeviceInfoController : ControllerBase
    {
        [HttpPost]
        [Route("Delete")]
        public ResponseMessage Delete(SubDeviceInfo t)
        {
            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.Delete(t);
        }
        [HttpPost]
        [Route("Insert")]
        public ResponseMessage Insert(SubDeviceInfo t)
        {

            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.Insert(t);
        }
        [HttpPost]
        [Route("SelectAllByFilter")]
        public ResponseMessage SelectAllByFilter(SubDeviceInfo t, int startindex, int endindex)
        {
            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.SelectAllByFilter(t, startindex, endindex);
        }
        [HttpPost]
        [Route("SelectAllData")]
        public ResponseMessage SelectAllData()
        {
            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.SelectAllData();
        }
        [HttpPost]
        [Route("SelectByFilter")]
        public ResponseMessage SelectByFilter(SubDeviceInfo t)
        {
            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.SelectByFilter(t);
        }
        [HttpPost]
        [Route("SelectByKey")]
        public ResponseMessage SelectByKey(int Key)
        {
            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.SelectByKey(Key);
        }
        [HttpPost]
        [Route("Update")]
        public ResponseMessage Update(SubDeviceInfo t)
        {
            DaServices<SubDeviceInfo> services = new DaServices<SubDeviceInfo>();
            return services.Update(t);
        }
    }
}
