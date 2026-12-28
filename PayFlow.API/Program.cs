using PayFlow.API.Infrastructure.Errors;
using PayFlow.Modules.Administration.Composition;
using PayFlow.Modules.Identity.Composition;
using PayFlow.Modules.Ledger.Composition;
using PayFlow.Modules.Merchants.Composition;
using PayFlow.Modules.Messaging.Composition;
using PayFlow.Modules.Payments.Composition;
using PayFlow.Modules.Pricing.Composition;
using PayFlow.Modules.Providers.Composition;
using PayFlow.Modules.Reconciliation.Composition;
using PayFlow.Modules.Reporting.Composition;
using PayFlow.Modules.Routing.Composition;
using PayFlow.Modules.Settlements.Composition;
using PayFlow.Modules.Verification.Composition;
using PayFlow.Modules.Webhooks.Composition;

var builder = WebApplication.CreateBuilder(args);

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not configured.");

//// Transitional context: retained so the existing Merchant migrations remain available
//// while the schema is moved to module-owned contexts in a deliberate migration.
//builder.Services.AddDbContext<PayFlowDbContext>(options => options.UseSqlServer(connectionString));

// Each module owns its own DbContext and persistence configuration.
builder.Services.AddAdministrationModule(builder.Configuration);
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddLedgerModule(builder.Configuration);
builder.Services.AddMerchantsModule(builder.Configuration);
builder.Services.AddMessagingModule(builder.Configuration);
builder.Services.AddPaymentsModule(builder.Configuration);
builder.Services.AddPricingModule(builder.Configuration);
builder.Services.AddProvidersModule(builder.Configuration);
builder.Services.AddReconciliationModule(builder.Configuration);
builder.Services.AddReportingModule(builder.Configuration);
builder.Services.AddRoutingModule(builder.Configuration);
builder.Services.AddSettlementsModule(builder.Configuration);
builder.Services.AddVerificationModule(builder.Configuration);
builder.Services.AddWebhooksModule(builder.Configuration);

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddControllers();

builder.Services.AddOpenApi();


builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
