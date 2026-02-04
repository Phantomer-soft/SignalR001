using SignalR001.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR(); 

//         CORS HER ŞEYE İZİN VERDİM TESTTEN SONRA KAPATIRIM 
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.SetIsOriginAllowed(origin => true) // Tüm originlere izin ver
        .AllowAnyMethod()                  // GET, POST vb. hepsine izin ver
        .AllowAnyHeader()                  // Tüm başlıklara izin ver
        .AllowCredentials()));             // Kimlik bilgilerine izin ver

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();
app.UseAuthorization();
app.MapControllers();

//            Hub Yönlendirmesi
app.MapHub<Hub01>("/hub01"); 

app.Run();