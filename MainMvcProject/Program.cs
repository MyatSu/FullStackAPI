using FluentValidation.AspNetCore;
using MainMvcProject.Data;
using MainMvcProject.Interfaces;
using MainMvcProject.Repositories;
using MainMvcProject.Services;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MainMvcProject.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddScoped<IPersonService,PersonService>();
builder.Services.AddScoped<IPersonRepository,PersonRepository>();

// ✅ NEW FluentValidation registration
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// ✅ Register validators
builder.Services.AddValidatorsFromAssemblyContaining<PersonDtoValidator>();

builder.Services.AddAutoMapper(typeof(Program));


var app = builder.Build();

// 🔹 AUTO-CREATE DATABASE & TABLES
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

//app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Persons}/{action=Index}/{id?}");


app.Run();
