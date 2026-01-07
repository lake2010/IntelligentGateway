using HDSmartCommunity.Models;
using HDSmartCommunity.Serial;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity.BUS.MqttBUS
{
    public class PZMqttClientBUS
    {
        IMqttClient _client;
        MqttClientOptions _options;
        public PZMqttClientBUS()
        {
            PZMqttClient client = SerialServer.PZMqttClient;
            this._client = client.MqttClient;
            this._options = client.Options;
        }



        public async Task<ResponseMessage> PublicMessage(string Topic, string Message, int QuantityOfLevel)
        {
            ResponseMessage response = await PublicAsyncMessage(Topic, Message, QuantityOfLevel);
            return response;
        }
        private async Task<ResponseMessage> PublicAsyncMessage(string Topic, string Message, int QuantityOfLevel)
        {
            ResponseMessage message = new ResponseMessage() { errcode = 0, errmsg = "", data = null };
            try
            {
                if (!this._client.IsConnected)
                {
                    await this._client.ConnectAsync(_options).ConfigureAwait(false);
                }
                await this._client.PublishAsync(new MQTTnet.MqttApplicationMessage()
                {
                    Payload = System.Text.UTF8Encoding.UTF8.GetBytes(Message),
                    QualityOfServiceLevel = (MQTTnet.Protocol.MqttQualityOfServiceLevel)QuantityOfLevel,
                    Topic = Topic,
                    Retain = false
                }).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                LogHelper.Log(e.ToString());

                message.errcode = 1;
#if DEBUG
                message.errmsg = e.ToString();
#else
                message.errmsg = $"发送{Topic}主题错误";
#endif
                return message;
            }
            return message;
        }

    }
}
