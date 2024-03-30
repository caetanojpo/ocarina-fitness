using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Context;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository;
using OcarinaFitnessApi.UseCase.Exercise;
using OcarinaFitnessApi.UseCase.HealthRoutine;
using OcarinaFitnessApi.UseCase.User;
using System.Text;

namespace OcarinaFitnessApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();

            services.AddDbContext<PgContext>(opts =>
                opts.UseNpgsql(Configuration.GetConnectionString("DbConnection")));
            services.AddDbContext<UserIdentityContext>(opts =>
            opts.UseNpgsql(Configuration.GetConnectionString("DbConnection")));

            services.AddIdentity<UserEntity, IdentityRole>()
                .AddEntityFrameworkStores<UserIdentityContext>()
                .AddDefaultTokenProviders();


            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddSwaggerGen();

            services.AddScoped<UserRepository, UserEntityRepository>();
            services.AddScoped<ExerciseRepository, ExerciseEntityRepository>();
            services.AddScoped<HealthRoutineRepository, HealthRoutineEntityRepository>();
            services.AddTransient<CreateUser>();
            services.AddTransient<FindUser>();
            services.AddTransient<UpdateUser>();
            services.AddTransient<CreateExercise>();
            services.AddTransient<FindExercise>();
            services.AddTransient<FindHealthRoutine>();
            services.AddTransient<UpdateHealthRoutine>();
            services.AddTransient<CreateHealthRoutine>();
            services.AddTransient<ValidateConsecutiveDays>();
            services.AddTransient<LoginService>();
            services.AddTransient<TokenService>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
