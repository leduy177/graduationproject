using Business.AutoMapper;
using Business.Hubs;
using Business.IServices;
using Business.Services;
using Data.Data;
using Data.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Model.IRepository;
using Model.Models;
using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

//SignalR
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddHttpLogging(o =>
{
    o.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
    o.RequestBodyLogLimit = 4096;
    o.ResponseBodyLogLimit = 4096;
});

// DbContext
builder.Services.AddDbContext<SepV2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity (int key)
builder.Services
    .AddIdentityCore<UserAccount>(o => { o.User.RequireUniqueEmail = true; })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<SepV2Context>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IDBContext, SepV2Context>();

//Club
builder.Services.AddScoped<IBaseRepositoty<Club>, BaseRepository<Club>>();
builder.Services.AddScoped<IClubServices, ClubServices>();

//Registration
builder.Services.AddScoped<IBaseRepositoty<Registration>, BaseRepository<Registration>>();
builder.Services.AddScoped<IRegistrationServices, RegistrationServices>();

//Person
builder.Services.AddScoped<IBaseRepositoty<Person>, BaseRepository<Person>>();

//Group
builder.Services.AddScoped<IBaseRepositoty<Group>, BaseRepository<Group>>();
builder.Services.AddScoped<IGroupServices, GroupServices>();

//Student
builder.Services.AddScoped<IBaseRepositoty<Student>, BaseRepository<Student>>();

//ClubInformation
builder.Services.AddScoped<IBaseRepositoty<ClubInfomation>, BaseRepository<ClubInfomation>>();



//ClubAccount
builder.Services.AddScoped<IBaseRepositoty<ClubAccount>, BaseRepository<ClubAccount>>();

//ClubLeader
builder.Services.AddScoped<IBaseRepositoty<ClubLeader>, BaseRepository<ClubLeader>>();

//GroupAccount
builder.Services.AddScoped<IBaseRepositoty<GroupAccount>, BaseRepository<GroupAccount>>();

//AssigTask
builder.Services.AddScoped<IBaseRepositoty<GroupAction>, BaseRepository<GroupAction>>();
builder.Services.AddScoped<IBaseRepositoty<MemberAction>, BaseRepository<MemberAction>>();
builder.Services.AddScoped<IAssignTaskByClubLeader, AssignTaskByClubLeader>();

//TypeActivity
builder.Services.AddScoped<IBaseRepositoty<TypeActivity>, BaseRepository<TypeActivity>>();
builder.Services.AddScoped<ITypeActivityServices, TypeActivityServices>();


//Approval
builder.Services.AddScoped<IBaseRepositoty<Approval>, BaseRepository<Approval>>();

// Activity
builder.Services.AddScoped<IBaseRepositoty<Activity>, BaseRepository<Activity>>();
builder.Services.AddScoped<IActivityOfClubServices, ActiveOfClubServices>();

// ActivityDetail
builder.Services.AddScoped<IBaseRepositoty<ActivityDetail>, BaseRepository<ActivityDetail>>();
builder.Services.AddScoped<IActiveDetailOfClubServices, ActivityDetailOfClubServices>();
// Services
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddSingleton<IVerificationCodeStore, MemoryVerificationCodeStore>();

//Hubs
builder.Services.AddSingleton<IHubFilter, LoggingHubFilter>();
//SignalR
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddSignalR(o => { o.EnableDetailedErrors = true; }).AddJsonProtocol();

//FileStorage
builder.Services.AddScoped<IBaseRepositoty<FileStorage>, BaseRepository<FileStorage>>();
builder.Services.AddScoped<IFileStorageServices, FileStorageServices>();

//Automapper
builder.Services.AddAutoMapper(typeof(ClubMapperProfile));
//Chat

builder.Services.AddScoped<IGeminiService, GeminiService>();
builder.Services.AddScoped<IChatHistoryService, ChatHistoryService>();
builder.Services.AddScoped<IChatSessionService, ChatSessionService>();
builder.Services.AddScoped<IChatService, ChatServiceV2>();




// CORS
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("AllowSpa", p => p
        .WithOrigins(
            "https://localhost:7021",
            "https://localhost:5001",
            "http://localhost:5002",
            "http://localhost:3000"  // Frontend React
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .SetIsOriginAllowedToAllowWildcardSubdomains()
    );
    
    // Policy mở rộng cho development
    opts.AddPolicy("AllowAll", p => p
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod()
    );
});

// DataProtection: tránh mất state khi hot-reload
var dpDir = Path.Combine(builder.Environment.ContentRootPath, "dpkeys");
Directory.CreateDirectory(dpDir);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dpDir))
    .SetApplicationName("SEP490");

// Auth: JWT (default) + External cookie + Google
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            ),
            // (thêm từ đoạn 1)
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };

        // (bổ sung từ đoạn 1) Cho phép đọc token từ Query/Header/Cookie để hỗ trợ SignalR
        opts.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var path = context.HttpContext.Request.Path;

                // 1) Query (SignalR/WebSocket)
                var accessToken = context.Request.Query["access_token"];

                // 2) Header Authorization: Bearer ...
                if (string.IsNullOrEmpty(accessToken))
                {
                    var auth = context.Request.Headers["Authorization"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(auth) &&
                        auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    {
                        accessToken = auth.Substring("Bearer ".Length).Trim();
                    }
                }

                // 3) Cookie phiên
                if (string.IsNullOrEmpty(accessToken) &&
                    context.Request.Cookies.TryGetValue("X-Auth-Token", out var cookieToken))
                {
                    accessToken = cookieToken;
                }

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs/notifications"))
                {
                    context.Token = accessToken; // cho SignalR
                }
                else if (!string.IsNullOrEmpty(accessToken))
                {
                    context.Token = accessToken; // cho API thường
                }

                return Task.CompletedTask;
            }
        };
    })
    .AddCookie(IdentityConstants.ExternalScheme, opt =>
    {
        opt.Cookie.Name = ".AspNetCore.Identity.External";
        opt.Cookie.HttpOnly = true;
        opt.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
        opt.Cookie.SameSite = SameSiteMode.None;         // cho phép cross-site redirect
    })
    .AddGoogle("Google", options =>
    {
        options.SignInScheme = IdentityConstants.ExternalScheme;
        options.ClientId = builder.Configuration["Google:ClientId"]!;
        options.ClientSecret = builder.Configuration["Google:ClientSecret"]!;
        options.CallbackPath = builder.Configuration["Google:CallbackPath"] ?? "/signin-google";
        options.SaveTokens = true;

        // scopes & claim mapping (bắt buộc)
        options.Scope.Add("openid");
        options.Scope.Add("email");
        options.Scope.Add("profile");

        options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "sub"); // quan trọng
        options.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
        options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
        options.ClaimActions.MapJsonKey(ClaimTypes.GivenName, "given_name");
        options.ClaimActions.MapJsonKey(ClaimTypes.Surname, "family_name");

        // Cookie correlation (state)
        options.CorrelationCookie.HttpOnly = true;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.CorrelationCookie.SameSite = SameSiteMode.None;

        // ĐẢM BẢO có "LoginProvider" cho SignInManager.GetExternalLoginInfoAsync()
        options.Events.OnCreatingTicket = ctx =>
        {
            ctx.Properties.Items["LoginProvider"] = ctx.Scheme.Name; // "Google"
            return Task.CompletedTask;
        };

        // (bổ sung từ đoạn 1) Ép Google luôn hiện "Choose an account"
        options.Events.OnRedirectToAuthorizationEndpoint = context =>
        {
            var sep = context.RedirectUri.Contains('?') ? "&" : "?";
            context.Response.Redirect(context.RedirectUri + sep + "prompt=select_account");
            return Task.CompletedTask;
        };
    });

// (giữ nguyên như đoạn 2: đăng ký Identity lần 2)
builder.Services
    .AddIdentityCore<UserAccount>(o => { o.User.RequireUniqueEmail = true; })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<SepV2Context>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddAuthorization();

// Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SEP490 API", Version = "v1" });
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Nhập 'Bearer {your JWT}'",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { securityScheme, new string[] { } } });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // (bổ sung từ đoạn 1)
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// (bổ sung từ đoạn 1)
app.UseHttpLogging();
app.UseStaticFiles();

// (Nếu có proxy/IIS/ngrok)
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost
});

// SameSite=None hoạt động đúng
app.UseCookiePolicy(new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.Unspecified,
    Secure = CookieSecurePolicy.Always
});

// CORS trước auth (đúng như đoạn 2)
app.UseCors("AllowSpa");

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<NotificationHub>("/hubs/notifications");
app.MapControllers();

app.MapGet("/diag/auth", (HttpContext http) =>
{
    var user = http.User;
    return Results.Ok(new
    {
        isAuthenticated = user?.Identity?.IsAuthenticated == true,
        name = user?.Identity?.Name,
        authType = user?.Identity?.AuthenticationType,
        claims = user?.Claims?.Select(c => new { c.Type, c.Value })
    });
});

// Seed (tuỳ chọn)
using (var scope = app.Services.CreateScope())
{
    await SeedRolesAndUsersAsync(scope.ServiceProvider);
}

app.Run();

static async Task SeedRolesAndUsersAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<int>>>();
    var userManager = services.GetRequiredService<UserManager<UserAccount>>();

    string[] roles = { "ADMIN", "MANAGER", "MEMBER", "VIEWER", "STUDENT", };
    foreach (var role in roles)
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole<int>(role));

    static async Task CreateUserWithRoleAsync(UserManager<UserAccount> um, string email, string password, string role)
    {
        var user = await um.FindByEmailAsync(email);
        if (user == null)
        {
            user = new UserAccount
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                IsActive = true
            };
            var created = await um.CreateAsync(user, password);
            if (!created.Succeeded)
            {
                var msg = string.Join("; ", created.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Seed user failed: {msg}");
            }
        }
        if (!await um.IsInRoleAsync(user!, role))
            await um.AddToRoleAsync(user!, role);
    }


    /*  (giữ nguyên phần comment như đoạn 2)
    await CreateUserWithRoleAsync(userManager, "admin@mail.com", "Admin@123", "ADMIN");
    await CreateUserWithRoleAsync(userManager, "author@mail.com", "Author@123", "STAFF");
    await CreateUserWithRoleAsync(userManager, "member@mail.com", "Member@123", "MEMBER");
    await CreateUserWithRoleAsync(userManager, "viewer@mail.com", "Viewer@123", "VIEWER");
    await CreateUserWithRoleAsync(userManager, "viewer1@mail.com", "Viewer@123", "VIEWER");
    await CreateUserWithRoleAsync(userManager, "viewer2@mail.com", "Viewer@123", "VIEWER");
    await CreateUserWithRoleAsync(userManager, "viewer3@mail.com", "Viewer@123", "VIEWER");
    await CreateUserWithRoleAsync(userManager, "viewer4@mail.com", "Viewer@123", "VIEWER");
    await CreateUserWithRoleAsync(userManager, "viewer5@mail.com", "Viewer@123", "VIEWER");
    await CreateUserWithRoleAsync(userManager, "viewer6@mail.com", "Viewer@123", "VIEWER");
     await CreateUserWithRoleAsync(userManager, "viewer7@mail.com", "Viewer@123", "VIEWER");
    */

    // await CreateUserWithRoleAsync(userManager, "member1@mail.com", "Member@123", "MEMBER");


}
