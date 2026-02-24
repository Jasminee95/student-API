using student_API.DTOs;
using student_API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IStudentService, StudentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/students", (IStudentService svc) => svc.GetAll());

app.MapGet("/students/{id:int}", (int id, IStudentService svc)
    => svc.GetById(id) is { } s ? Results.Ok(s) : Results.NotFound());

app.MapPost("/students", (StudentCreateDto dto, IStudentService svc) =>
{
    var student = svc.Create(dto.Name, dto.Age);

    return student is null
        ? Results.BadRequest()
        : Results.Created($"/students/{student.Id}", student);
});

app.MapPut("/students/{id:int}",
    (int id, StudentUpdateDto dto, IStudentService svc) =>
    {
        var updated = svc.Update(id, dto.Name, dto.Age);

        return updated is null
            ? Results.NotFound()
            : Results.Ok(updated);
    });

app.MapDelete("/students/{id:int}", (int id, IStudentService svc)
    => svc.Delete(id) ? Results.Ok() : Results.NotFound());

app.Run();

