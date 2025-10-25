using Confluent.Kafka;
using EventProducer;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
builder.Services.AddScoped<IProducerService, ProducerService>();

var producerConfig = new ProducerConfig();

var producerTopic = builder.Configuration.GetValue<string>("Topic");
builder.Configuration.Bind("ProducerConfig", producerConfig);

builder.Services.AddSingleton<ProducerConfig>(producerConfig);
builder.Services.AddSingleton(producerTopic);

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.MapGet("/", () => "Hello World!");

app.MapPost("/send", async (http) =>
{
    var message = "";
    using (StreamReader sr = new StreamReader(http.Request.Body))
    {
        message = await sr.ReadToEndAsync();
    }
    var svc = http.RequestServices.GetRequiredService<IProducerService>();
    await svc.SetTopic(producerTopic);
    try
    {
        if (message == null)
        {
            throw new InvalidDataException("Must have a message body.");

        }
        await svc.send(message?.ToString());
    }
    catch (Exception ex)
    {
        await http.Response.BodyWriter.WriteAsync(System.Text.Encoding.ASCII.GetBytes(ex.Message));
        http.Response.StatusCode = 500;
    }
    http.Response.StatusCode = 200;
});

app.Run();
