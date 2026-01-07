using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HDSmartCommunity.Serial
{
    public static class SerialExtensions
    {
        public static IApplicationBuilder UseSerialServer(this IApplicationBuilder app)
        {
            var server = app.ApplicationServices.GetRequiredService<SerialServer>();

            return app;
        }
    }
}
