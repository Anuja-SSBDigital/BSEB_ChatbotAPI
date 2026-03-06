using Bseb_Apis.ServiceContracts;
using Bseb_Apis.Services;
using DinkToPdf;
using DinkToPdf.Contracts;
using PuppeteerSharp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IDatabaseService>(sp =>
    new DatabaseService(builder.Configuration.GetConnectionString("DefaultLocalConnection")));
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddControllers();


// REQUIRED for Razor Views inside API
builder.Services.AddMvc()
    .AddRazorRuntimeCompilation();

// DinkToPdf (FREE)
builder.Services.AddSingleton<IConverter>(
    new SynchronizedConverter(new PdfTools())
);

// PDF service
builder.Services.AddScoped<PdfService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



app.Run();
