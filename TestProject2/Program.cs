
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);


//Testing git work tree adding
//builder.Services.AddRateLimiter(options =>
//{
//    // 1️ Fixed Window
//    options.AddFixedWindowLimiter("fixed", opt =>
//    {
//        opt.PermitLimit = 5; // max requests
//        opt.Window = TimeSpan.FromSeconds(10); // time window
//        opt.QueueLimit = 0; // wait queue
//    });

//    // 2️ Token Bucket
//    //options.AddTokenBucketLimiter("token", opt =>
//    //{
//    //    opt.TokenLimit = 5; // bucket size
//    //    opt.TokensPerPeriod = 1; // refill rate
//    //    opt.ReplenishmentPeriod = TimeSpan.FromSeconds(1);
//    //});

//    options.AddPolicy("token-policy", context =>
//    {
//        var clientId = context.Request.Headers["ClientId"].FirstOrDefault() ?? "anon";

//        return RateLimitPartition.GetTokenBucketLimiter(clientId, _ =>
//            new TokenBucketRateLimiterOptions
//            {
//                TokenLimit = 5,
//                TokensPerPeriod = 1,
//                ReplenishmentPeriod = TimeSpan.FromSeconds(1),
//                QueueLimit = 2,
//                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
//                AutoReplenishment = true
//            });
//    });

//    // 3️ Concurrency
//    options.AddConcurrencyLimiter("concurrent", opt =>
//    {
//        opt.PermitLimit = 2; // max parallel requests
//        opt.QueueLimit = 2;
//    });

//    options.OnRejected = async (context, token) =>
//    {
//        context.HttpContext.Response.StatusCode = 429;

//        await context.HttpContext.Response.WriteAsync(
//            "Too many requests. Please try again later.",
//            token);
//    };
//});



Console.WriteLine(builder.Environment.EnvironmentName);


// Add services to the container.
builder.Services.AddControllersWithViews();



var app = builder.Build();

app.UseRateLimiter();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.Use(async (context, next) =>
{
    Console.WriteLine("Before Middleware 1");

    await next(); // calls next middleware

    Console.WriteLine("After Middleware 1");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Before Middleware 2");

    await next();

    Console.WriteLine("After Middleware 2");
});


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.MapGet("/fixed", async () =>
{
    await Task.Delay(200000); // simulate heavy work
    return "Fixed Window";

})
.RequireRateLimiting("fixed");
//.RequireRateLimiting("concurrent");

app.MapGet("/token", () => "Token bucket")
   .RequireRateLimiting("token");

app.MapGet("/concurrent", async () =>
{
    await Task.Delay(5000); // simulate heavy work
    return "Done";
}).RequireRateLimiting("concurrent");


app.MapFallback(async context =>
{
    Console.WriteLine("Inside Run Middleware");

    await context.Response.WriteAsync("Hello");
});


app.Run();


public class EmailSettings
{
    public string name {  get; set; }
}
