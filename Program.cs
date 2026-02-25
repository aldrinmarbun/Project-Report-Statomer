using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Report.Data;
using Auth.Data;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using TaxIdnProject.Models;
using TaxIdnProject.Data;
using TaxIdnProject.API;
using TaxIdnProject.InternalService;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;



var builder = WebApplication.CreateBuilder(args);

// DEV
// Configure Kestrel to listen on all interfaces
// builder.WebHost.UseUrls("http://*:5000", "https://*:5001");


// Configure DbContext and logging
builder.Services.AddDbContext<ReportContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ReportContext") ?? throw new InvalidOperationException("Connection string 'ReportContext' not found."))
);


// Auth


builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AuthContext"))
);

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AuthDbContext>();

// END AUTH


string _conn = builder.Configuration.GetConnectionString("ReportContext") ?? throw new InvalidOperationException("Connection string 'ReportContext' not found.");

builder.Logging.ClearProviders();

// Configure logging
builder.Logging.AddConsole();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("AccountingOnly", policy => policy.RequireRole("Accounting", "Admin"));
    options.AddPolicy("MarketingOnly", policy => policy.RequireRole("Marketing", "Admin"));
    options.AddPolicy("FinanceOnly", policy => policy.RequireRole("Finance", "Admin"));
    options.AddPolicy("QAOnly", policy => policy.RequireRole("QA", "Admin"));

});


// Add services to the container.
builder.Services.AddRazorPages(
    options =>
    {
        options.Conventions.AuthorizeFolder("/");


        // Per Folder Role FILTER 
        options.Conventions.AuthorizeFolder("/AdminModule/", policy: "AdminOnly");
        options.Conventions.AuthorizeFolder("/MarketingModule/", policy: "MarketingOnly");

        // QC
        options.Conventions.AuthorizeFolder("/COAMenu/", policy: "QAOnly");
        options.Conventions.AuthorizeFolder("/CertificateOfAnalysis/", policy: "QAOnly");

        // Accounting 
        options.Conventions.AuthorizeFolder("/AccountingModule/", policy: "AccountingOnly");

        // Finance 
        options.Conventions.AuthorizeFolder("/FinanceModule/", policy: "FinanceOnly");
    }


);


builder.Services.AddControllers(
    options =>
    {
        // Require authentication for all controllers
        AuthorizationPolicy policy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

        options.Filters.Add(new Microsoft.AspNetCore.Mvc.Authorization.AuthorizeFilter(policy));
    }
);


// ini mungkin error
builder.Services.AddSingleton<COANumberService>(sp => { return new COANumberService(_conn); });
builder.Services.AddSingleton<UniversalLockSevice>(sp => { return new UniversalLockSevice(); });
builder.Services.AddSingleton<FinanceLockService>(sp => { return new FinanceLockService(); });

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(300);




    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

 
});

//    // Optional: set login path
//     options.LoginPath = "/Identity/Account/Login";

//     // Cookies Last for 8 Hours 
//     options.ExpireTimeSpan = TimeSpan.FromHours(8);
//     // Reset the session timeout if the user is active
//     options.SlidingExpiration = true;
var app = builder.Build();

// Ensure routing and other middlewares are set up before error handling
app.UseRouting();




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.UseExceptionHandler("/Error");
    /// BLOCK Prod Error
    app.UseExceptionHandler(appError =>
    {
        appError.Run(async context =>
        {
            // Get the exception from the context features
            var exceptionFeature = context.Features.Get<IExceptionHandlerPathFeature>();
            var exception = exceptionFeature?.Error;

            // Get the request ID (from the current activity or trace identifier)
            var requestId = Activity.Current?.Id ?? context.TraceIdentifier;

            // Store the exception and request ID in context items
            context.Items["Exception"] = exception;
            context.Items["RequestId"] = requestId;


            Console.WriteLine($"Request ID         : {requestId}");
            Console.WriteLine($"Exception Message  : {exception?.Message}");

            CustomException cex = new CustomException();
            cex.errorCode = 194;
            cex.backUrl = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path.ToString().TrimStart('/')}";
            cex.message = context.Request.Path.ToString().TrimStart('/');
            cex.detail = exception?.Message;

            Console.WriteLine($"Back URL            : {cex.backUrl}");
            Console.WriteLine($"Path Eq             : {context.Request.Path}");


            string b64URL = B64Manipulation.EncodeB64BaseToB64URL(cex.getSerializedB64());
            var redirectUrl = $"/Error?errorCode={b64URL}";
            // Now, you can pass the exception and request ID to the error page
            //context.Response.Redirect("/Error");
            context.Response.Redirect(redirectUrl);
        });
    });
    ///
    app.UseHsts();
}
else
{



    app.UseDeveloperExceptionPage();
    
    /// BLOCK Prod Error
    //app.UseExceptionHandler(appError =>
    //{
    //    appError.Run(async context =>
    //    {
    //        // Get the exception from the context features
    //        var exceptionFeature = context.Features.Get<IExceptionHandlerPathFeature>();
    //        var exception = exceptionFeature?.Error;

    //        // Get the request ID (from the current activity or trace identifier)
    //        var requestId = Activity.Current?.Id ?? context.TraceIdentifier;

    //        // Store the exception and request ID in context items
    //        context.Items["Exception"] = exception;
    //        context.Items["RequestId"] = requestId;


    //        Console.WriteLine($"Request ID         : {requestId}");
    //        Console.WriteLine($"Exception Message  : {exception?.Message}");

    //        CustomException cex = new CustomException();
    //        cex.errorCode = 194;
    //        cex.backUrl = $"{context.Request.Scheme}://{context.Request.Host}/{context.Request.Path}";
    //        cex.message = context.Request.Path.ToString().TrimStart('/');
    //        cex.detail = exception?.Message;

    //        Console.WriteLine($"Back URL            : {cex.backUrl}");
    //        string b64URL = B64Manipulation.EncodeB64BaseToB64URL(cex.getSerializedB64());
    //        var redirectUrl = $"/Error?errorCode={b64URL}";
    //        // Now, you can pass the exception and request ID to the error page
    //        //context.Response.Redirect("/Error");
    //        context.Response.Redirect(redirectUrl);
    //    });
    //});
    /// 



    //app.UseMigrationsEndPoint();
    app.UseHsts();
}


// Database initialization
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider.GetRequiredService<ReportContext>();
//     context.Database.EnsureCreated();
//     // DbInitializer.Initialize(context);
// }

//app.Use(async (context, next) =>
//{

//    var activityId = Activity.Current?.Id;
//    var traceId = context.TraceIdentifier;
//    Console.WriteLine($"ActivityId: {activityId}, TraceId: {traceId}");
//    string n = context.Features.Get<IExceptionHandlerPathFeature>()?.Error.Message ?? "No Exception";
//    Console.WriteLine($"Exception Message : {n}");
//    await next();
//});

app.UseHttpsRedirection();
app.UseStaticFiles();
//app.UseRouting();

app.UseAuthentication();   // 🔑 REQUIRED
app.UseAuthorization();
app.UseSession();
app.MapRazorPages();
app.MapControllers();


app.Run();



