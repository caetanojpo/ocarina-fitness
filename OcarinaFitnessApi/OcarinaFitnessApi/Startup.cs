using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Context;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository;
using OcarinaFitnessApi.UseCase.User;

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
            services.AddDbContext<UserContext>(opts =>
                opts.UseNpgsql(Configuration.GetConnectionString("DbConnection")));
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddSwaggerGen();

            services.AddScoped<UserRepository, UserEntityRepository>();
            services.AddTransient<CreateUser>();
            services.AddTransient<FindUser>();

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
