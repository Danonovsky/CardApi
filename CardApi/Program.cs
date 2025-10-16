using System.Text.Json.Serialization;
using CardApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<CardService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/allowed-actions", async (string userId, string cardId, CardService service) =>
{
    var cardDetails = await service.GetCardDetails(userId, cardId);
    if (cardDetails is null)
    {
        return Results.NotFound();
    }
    var allowedActions =  service.GetAllowedActions(cardDetails!);
    return Results.Ok(allowedActions);
});

app.Run();