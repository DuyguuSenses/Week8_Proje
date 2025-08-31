//Model,view,controller

var builder = WebApplication.CreateBuilder(args);


//builder ile yazýlacak iþlemler builder.Build() kodundan önce yazýlmalý 
//builder.Services.AddControllers();    //Eðer projede html tasarýmý css ler kullanmýcaksak bu yazýlmalý

builder.Services.AddControllersWithViews();   //Projenin view leri ve controller larý olan bir proje olduðunu söylüyoruz.
var app = builder.Build();

 

//uri üzerinden hangi formatla istek atýlacaðýný belirtiyoruz
app.MapControllerRoute(

    name: "default",
    pattern:"{Controller=Home}/{action=Index}"

    ) ;

//controller içerisindeki metot action

app.Run();
