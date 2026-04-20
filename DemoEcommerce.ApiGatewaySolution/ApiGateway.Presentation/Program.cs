using Ocelot.DependencyInjection;
using Ocelot.Cache.CacheManager;
using eCommerce.SharedLibrary.DependencyInjection;
using Ocelot.Middleware;
using ApiGateway.Presentation.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
builder.Services.AddOcelot();
//.AddCacheManager(x => x.WithDictionaryHandle());
JWTAuthenticationScheme.AddJWTAuthenticationScheme(builder.Services, builder.Configuration);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyHeader()
        .AllowAnyMethod()
        .AllowAnyOrigin();
    });

});
var app = builder.Build();
app.UseHttpsRedirection();
app.UseCors();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();  
app.UseMiddleware<AddSignatureToRequest>();
await app.UseOcelot();
app.Run();
