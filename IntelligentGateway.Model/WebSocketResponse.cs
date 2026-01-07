namespace IntelligentGateway.Model
{
    public class WebSocketResponse
    {
        
        public object data { get; set; }
        public int req_id { get; set; }
        public string method { get; set; }
        public int code { get; set; }
        public string msg { get; set; }
    }
}
