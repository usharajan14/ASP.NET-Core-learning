var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// (This is where you register services for dependency injection,
// configure options, and add middleware services to the application.)
builder.Services.AddControllersWithViews();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    
}

app.UseHttpsRedirection();
app.UseRouting();
app.MapStaticAssets();

app.UseSwagger();

app.UseSwaggerUI();

app.UseAuthorization();



// Routing looks at the URL and decides which controller and action should handle it.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
