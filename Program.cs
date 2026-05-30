using uchebka1.Repositories;
using uchebka1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<INoteRepository, JsonNoteRepository>();
builder.Services.AddScoped<INoteService, NoteService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.UseStaticFiles();
app.Run();
