using Back.Services;
using Classes.Entities;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

//Builder config
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<NoteServices>();
builder.Services.AddScoped<ApplicationUserServices>();
builder.Services.AddScoped<ApplicationUserServices>();

builder.Services.AddSqlite<ToDoListContext>("Data Source =ToDoList.db");

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
   
}).AddEntityFrameworkStores<ToDoListContext>();
//Serviço de autenticação do Asp net

//App config
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();  
app.UseAuthorization();
app.MapControllers();
app.Run();
