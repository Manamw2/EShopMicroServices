using Carter;
using Marten;
using MediatR;
using FluentValidation;
using BuildingBlocks.Behaviors;
using BuildingBlocks.Exceptions.Handler;
using Basket.API.Data;
using Discount.Grpc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarter();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblies(typeof(Program).Assembly);
    //behaviors will be executed based on order of registering them here
    config.AddOpenBehavior(typeof(ValidationBehavior<,>)); // executed first
    config.AddOpenBehavior(typeof(LoggingBehavior<,>)); // executed second
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
builder.Services.AddExceptionHandler<CustomExceptionHandler>();

builder.Services.AddMarten(options =>
{
    options.Connection(builder.Configuration.GetConnectionString("Database")!);
}).UseLightweightSessions();
/*if (builder.Environment.IsDevelopment())
    builder.Services.InitializeMartenWith<CatalogIntialData>();*/

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

builder.Services.AddScoped<IBasketRepository, BasketRepository>();
builder.Services.Decorate<IBasketRepository, CashedBasketRepository>();
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["GrpcSettings:DiscountUrl"]!);
}).ConfigurePrimaryHttpMessageHandler(() =>
{
    var handler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };

    return handler;
});
var app = builder.Build();

app.MapCarter();

app.UseExceptionHandler(options => { });

app.Run();
