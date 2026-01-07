using IntelligentGateway.Model;
using IntelligentGateway.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntelligentGateway.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignalPointController : ControllerBase
    {
        [HttpPost]
        [Route("Delete")]
        public ResponseMessage Delete(SignalPoint t)
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.Delete(t);
        }
        [HttpPost]
        [Route("Insert")]
        public ResponseMessage Insert(SignalPoint t)
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.Insert(t);
        }
        [HttpPost]
        [Route("InsertList")]
        public ResponseMessage InsertList(List<SignalPoint> t)
        {
            SignalPointServices services = new SignalPointServices();
            return services.InsertList(t);
        }
        [HttpPost]
        [Route("SelectAllByFilter")]
        public ResponseMessage SelectAllByFilter(SignalPoint t, int startindex, int endindex)
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.SelectAllByFilter(t, startindex, endindex);
        }
        [HttpPost]
        [Route("SelectAllData")]
        public ResponseMessage SelectAllData()
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.SelectAllData();
        }
        [HttpPost]
        [Route("SelectByFilter")]
        public ResponseMessage SelectByFilter(SignalPoint t)
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.SelectByFilter(t);
        }
        [HttpPost]
        [Route("SelectByKey")]
        public ResponseMessage SelectByKey(int Key)
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.SelectByKey(Key);
        }
        [HttpPost]
        [Route("Update")]
        public ResponseMessage Update(SignalPoint t)
        {
            DaServices<SignalPoint> services = new DaServices<SignalPoint>();
            return services.Update(t);
        }
    }
}
