using Yarp.ReverseProxy;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapReverseProxy(pipeline =>
{
    // silly, dont use dynamic cluster logic in code
    // pipeline.Use(async (context, next) =>
    // {
    //     var lookup = context.RequestServices.GetRequiredService<IProxyStateLookup>();
    //
    //     var rnd = Random.Shared.Next(0, 100);
    //     var clusterId = rnd  > 50 ? "mobile" : "web";
    //
    //     if (!lookup.TryGetCluster(clusterId, out var cluster))
    //     {
    //         context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
    //         await context.Response.WriteAsync($"Cluster '{clusterId}' not found.");
    //         return;
    //     }
    //
    //     context.ReassignProxyRequest(cluster);
    //
    //     await next();
    // });
    
    pipeline.UseSessionAffinity();
    pipeline.UseLoadBalancing();
});

app.MapFallback(async ctx =>
{
   await ctx.Response.WriteAsJsonAsync(new { code = 123, error = "kekw" });
});


await app.RunAsync();