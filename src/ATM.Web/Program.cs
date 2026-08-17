using ATM.Web.Components;
using ATM.Web.Domain;
using ATM.Web.Features.Accounts.GetBalance;
using ATM.Web.Features.Transactions.Deposit;
using ATM.Web.Features.Transactions.GetHistory;
using ATM.Web.Features.Transactions.Transfer;
using ATM.Web.Features.Transactions.Withdraw;
using ATM.Web.Infrastructure;
using ATM.Web.Infrastructure.Behaviors;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=atm.db"));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(ATM.Shared.ICommand<>).Assembly,
    typeof(Program).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(ATM.Shared.ICommand<>).Assembly);

builder.Services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(MediatR.IPipelineBehavior<,>), typeof(TransactionBehavior<,>));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseHsts();
}

app.UseExceptionHandler(errApp => errApp.Run(async context =>
{
    var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
    var exception = feature?.Error;

    context.Response.ContentType = "text/plain";

    switch (exception)
    {
        case DomainException domainEx:
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync(domainEx.Message);
            break;
        case ValidationException validationEx:
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync(string.Join("; ", validationEx.Errors.Select(e => e.ErrorMessage)));
            break;
        default:
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("An unexpected error occurred.");
            break;
    }
}));

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(ATM.Web.Client._Imports).Assembly);

app.MapGetBalance();
app.MapDeposit();
app.MapWithdraw();
app.MapTransfer();
app.MapGetHistory();

app.Run();
