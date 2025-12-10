using TPTODOS.Filters;
using TPTODOS.Manager;
using TPTODOS.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();//on peut travailler avec session son instancier 
builder.Services.AddScoped<ISessionManager,SessionManager>(); //il instance sessionmanager et lui donne au constructeur
builder.Services.AddScoped<AuthenticationFilter>();
builder.Services.AddScoped<ThemeFilter>();//pour enrigistrer le filter 
builder.Services.AddScoped<LoggingFilter>();//enrigistrer et appliquer le filter 
//les injctions de dep

var app = builder.Build();
//Middeleware
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();//verifier si cookie de session existe (recuperer) sinon cree une nouvelle session 
app.UseRouting(); 

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Todos}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
