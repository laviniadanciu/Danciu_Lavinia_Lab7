using gRPCClient_.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Grpc.Net.Client;
using Grpc.Core;
using Grpc.Services;
using Grpc;
namespace gRPCClient_.Controllers
{
    [Route("[controller]/[action]")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        /*
        public async Task<IActionResult> Unary()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);
            var reply = await client.SendStatusAsync(new SRequest { No = 3 });

            return View("ShowStatus", (object)ChangetoDictionary(reply));
        }*/
        [HttpGet("{id}")]
        public async Task<IActionResult> Unary(int id)
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            var reply = await client.SendStatusAsync(new SRequest { No = id });///parametrizarea

            return View("ShowStatus", (object)ChangetoDictionary(reply));
        }


        private Dictionary<string, string> ChangetoDictionary(SResponse response)
        {
            Dictionary<string, string> statusDict = new Dictionary<string, string>();
            foreach (StatusInfo status in response.StatusInfo)
                statusDict.Add(status.Author, status.Description);
            return statusDict;
        }


        /*
        public async Task<IActionResult> ServerStreaming()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            Dictionary<string, string> statusDict = new Dictionary<string, string>();

            var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(5));

            using (var call = client.SendStatusSS(new SRequest { }, cancellationToken:cts.Token))
            {
                try
                {
                    await foreach (var message in call.ResponseStream.ReadAllAsync())
                    {
                        statusDict.Add(message.StatusInfo[0].Author,message.StatusInfo[0].Description);
                    }
                }
                catch (RpcException ex) when (ex.StatusCode ==Grpc.Core.StatusCode.Cancelled)
                {
                    // Log Stream cancelled 
                }
            }

            return View("ShowStatus", (object)statusDict);
        }
        */
        [HttpGet("{seconds}")]
        public async Task<IActionResult> ServerStreaming(int seconds)
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            Dictionary<string, string> statusDict = new Dictionary<string, string>();

            var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(seconds)); //  parametrizarea

            using (var call = client.SendStatusSS(new SRequest { }, cancellationToken: cts.Token))
            {
                try
                {
                    await foreach (var message in call.ResponseStream.ReadAllAsync())
                    {
                        statusDict.Add(
                            message.StatusInfo[0].Author,
                            message.StatusInfo[0].Description
                        );
                    }
                }
                catch (RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.Cancelled)
                {
                    // Log Stream cancelled
                }
            }

            return View("ShowStatus", (object)statusDict);
        }




        /*

        public async Task<IActionResult> ClientStreaming()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            Dictionary<string, string> statusDict = new Dictionary<string, string>();
            int[] statuses = { 3, 2, 4 };

            using (var call = client.SendStatusCS())
            {
                foreach (var sT in statuses)
                {
                    await call.RequestStream.WriteAsync(new SRequest { No = sT });
                }
                await call.RequestStream.CompleteAsync();

                SResponse sRes = await call.ResponseAsync;

                foreach (StatusInfo status in sRes.StatusInfo)
                    statusDict.Add(status.Author, status.Description);
            }

            return View("ShowStatus", (object)statusDict);

        }*/

        ///Query string avem lista id
        public async Task<IActionResult> ClientStreaming(int[] ids)
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            Dictionary<string, string> statusDict = new Dictionary<string, string>();

            using (var call = client.SendStatusCS())
            {
                foreach (var id in ids)///parametrizare
                {
                    await call.RequestStream.WriteAsync(new SRequest { No = id });
                }

                await call.RequestStream.CompleteAsync();

                SResponse sRes = await call.ResponseAsync;

                foreach (StatusInfo status in sRes.StatusInfo)
                    statusDict[status.Author] = status.Description;
            }

            return View("ShowStatus", (object)statusDict);
        }


        /*
        public async Task<IActionResult> BiDirectionalStreaming()
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            Dictionary<string, string> statusDict = new Dictionary<string, string>();

            using (var call = client.SendStatusBD())
            {
                var responseReaderTask = Task.Run(async () =>
                {
                    while (await call.ResponseStream.MoveNext())
                    {
                        var response = call.ResponseStream.Current;
                        foreach (StatusInfo status in response.StatusInfo)
                            statusDict.Add(status.Author, status.Description);
                    }
                });

                int[] statusNo = { 3, 2, 4 };
                foreach (var sT in statusNo)
                {
                    await call.RequestStream.WriteAsync(new SRequest { No = sT });
                }

                await call.RequestStream.CompleteAsync();
                await responseReaderTask;
            }
            return View("ShowStatus", (object)statusDict);
        }*/


        ///Query string avem lista id
        public async Task<IActionResult> BiDirectionalStreaming(int[] ids)
        {
            var channel = GrpcChannel.ForAddress("https://localhost:7053");
            var client = new Greeter.GreeterClient(channel);

            Dictionary<string, string> statusDict = new Dictionary<string, string>();

            using (var call = client.SendStatusBD())
            {
                var responseReaderTask = Task.Run(async () =>
                {
                    while (await call.ResponseStream.MoveNext())
                    {
                        var response = call.ResponseStream.Current;
                        foreach (StatusInfo status in response.StatusInfo)
                            statusDict[status.Author] = status.Description;
                    }
                });

                // trimiti fiecare valoare
                foreach (var id in ids)///parametrizarea
                {
                    await call.RequestStream.WriteAsync(new SRequest { No = id });
                }

                await call.RequestStream.CompleteAsync();
                await responseReaderTask;
            }

            return View("ShowStatus", (object)statusDict);
        }



    }

}
