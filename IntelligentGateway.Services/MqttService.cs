using Google.Protobuf.WellKnownTypes;
using IntelligentGateway.Data;
using IntelligentGateway.Model;
using IntelligentGateway.Model.Panel;
using IntelligentGateway.Model.Platform;
using IntelligentGateway.Tools;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace IntelligentGateway.Services
{
    public class MqttService
    {
        public static void Run()
        {
            Task t = Task.Factory.StartNew(async () =>
            {
                //定时检查mqtt状态，定时发送心跳
                while (true)
                {
                    if (GlobalVariables.mqttClient == null || !GlobalVariables.mqttClient.IsConnected)
                    {
                        if (GlobalVariables.UseMqttCA == 1)
                        {
                            await TlsClientWithCA(GlobalVariables.MqttConfigInfoSetting.CAPath);
                        }
                        else
                        {
                            await ClientConnection();
                        }
                    }
                    else
                    {
                        SendHeart();
                    }

                    Task.Delay(10000).Wait();
                }
            });
        }

        public static bool SendHeart()
        {
            try
            {
                CancellationToken cancellationToken = new CancellationToken();
                GlobalVariables.mqttClient.PublishAsync(new MQTTnet.MqttApplicationMessage()
                {
                    Payload = UTF8Encoding.UTF8.GetBytes("550601116d"),
                    QualityOfServiceLevel = 0,
                    Topic = "to/adapter/command",
                    Retain = true
                }, cancellationToken).ConfigureAwait(false);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static async Task TlsClientWithCA(string caFile)
        {
            try
            {
                var mqttFactory = new MqttFactory();

                X509Certificate2 cacert = new X509Certificate2(File.ReadAllBytes(AppDomain.CurrentDomain.BaseDirectory + "/wwwroot" + caFile));

                using (GlobalVariables.mqttClient = mqttFactory.CreateMqttClient())
                {
                    var mqttClientOptions = new MqttClientOptionsBuilder().WithTcpServer(GlobalVariables.MqttConfigInfoSetting.ServerIP, int.Parse(GlobalVariables.MqttConfigInfoSetting.Port))
                        .WithCredentials(GlobalVariables.MqttConfigInfoSetting.UserName, GlobalVariables.MqttConfigInfoSetting.PassWord)
                        .WithTls(
                            new MqttClientOptionsBuilderTlsParameters()
                            {
                                UseTls = true,
                                SslProtocol = System.Security.Authentication.SslProtocols.Tls12,
                                CertificateValidationHandler = (certContext) =>
                                {
                                    X509Chain chain = new X509Chain();
                                    chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                                    chain.ChainPolicy.RevocationFlag = X509RevocationFlag.ExcludeRoot;
                                    chain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;
                                    chain.ChainPolicy.VerificationTime = DateTime.Now;
                                    chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 0, 0);
                                    chain.ChainPolicy.CustomTrustStore.Add(cacert);
                                    chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;

                                    // convert provided X509Certificate to X509Certificate2
                                    var x5092 = new X509Certificate2(certContext.Certificate);

                                    return chain.Build(x5092);
                                }
                            })
                        .Build();

                    using (var timeout = new CancellationTokenSource(5000))
                    {
                        await GlobalVariables.mqttClient.ConnectAsync(mqttClientOptions, timeout.Token);

                        CommServices.SendDebugData("SML Mqtt连接成功.");
                    }

                }
            }
            catch (Exception ex)
            {
                CommServices.SendDebugData("SML Mqtt连接异常：" + ex.ToString());
            }
        }

        public static async Task ClientConnection()
        {
            try
            {
                GlobalVariables.mqttClient = new MqttFactory().CreateMqttClient();
                MqttClientOptions _options = new MqttClientOptions();
                _options = new MqttClientOptions()
                {
                    ClientId = Guid.NewGuid().ToString().Substring(0, 13)
                };
                _options.ChannelOptions = new MqttClientTcpOptions()
                {
                    Server = GlobalVariables.MqttConfigInfoSetting.ServerIP,
                    Port = int.Parse(GlobalVariables.MqttConfigInfoSetting.Port),
                };
                string strName = GlobalVariables.MqttConfigInfoSetting.UserName;
                if (!string.IsNullOrEmpty(strName))
                {
                    _options.Credentials = new MqttClientCredentials()
                    {
                        Username = strName,
                        Password = System.Text.Encoding.Default.GetBytes(GlobalVariables.MqttConfigInfoSetting.PassWord)
                    };
                }
                _options.CleanSession = true;
                _options.KeepAlivePeriod = TimeSpan.FromSeconds(60);
                await GlobalVariables.mqttClient.ConnectAsync(_options);
            }
            catch (Exception ex)
            {
                CommServices.SendDebugData("Mqtt连接异常：" + ex.ToString());
            }
        }
    }
}
