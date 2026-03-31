using Stacker.Core.Repositories;
using Stacker.Infrastructure.Persistence.Repositories;
using Stacker.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Stacker.Infrastructure.Auth;
using Stacker.Core.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using Stacker.Application.Commands.CreateComment;
using Stacker.Application.Commands.CreateProject;
using Stacker.Application.Commands.CreateSkill;
using Stacker.Application.Commands.CreateUser;
using Stacker.Application.Commands.LoginUser;
using Stacker.Application.Commands.UpdateProject;
using Stacker.Application.Commands.UpdateSkill;
using Stacker.Application.Commands.UpdateUser;
using Stacker.Application.Validators;
using Stacker.Application.Behaviors;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.Audience = builder.Configuration["Jwt:Audience"];
    options.SaveToken = true;
    options.RequireHttpsMetadata = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

});

builder.Services.AddAuthorization();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

builder.Services.AddDbContext<StackerDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ISkillRepository, SkillRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddMediatR(typeof(CreateProjectCommand).Assembly);
builder.Services.AddTransient<IValidator<CreateUserCommand>, CreateUserCommandValidator>();
builder.Services.AddTransient<IValidator<UpdateUserCommand>, UpdateUserCommandValidator>();
builder.Services.AddTransient<IValidator<LoginUserCommand>, LoginUserCommandValidator>();
builder.Services.AddTransient<IValidator<CreateProjectCommand>, CreateProjectCommandValidator>();
builder.Services.AddTransient<IValidator<UpdateProjectCommand>, UpdateProjectCommandValidator>();
builder.Services.AddTransient<IValidator<CreateSkillCommand>, CreateSkillCommandValidator>();
builder.Services.AddTransient<IValidator<UpdateSkillCommand>, UpdateSkillCommandValidator>();
builder.Services.AddTransient<IValidator<CreateCommentCommand>, CreateCommentCommandValidator>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (ValidationException ex)
    {
        var errors = ex.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Falha na validação",
            Detail = "Um ou mais campos estão inválidos."
        });
    }
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
