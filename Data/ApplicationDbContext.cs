using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VoltageRegulatorApp.Models;

namespace VoltageRegulatorApp.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<LinearRegulator> LinearRegulators { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<LinearRegulator>().HasData(
            new LinearRegulator { Id = 1, RegulatorName = "LM317", OutputVoltage = 1.25m, MaxOutputCurrent = 1.5m, DropoutVoltage = 2.0m, InputVoltageMin = 3.0m, InputVoltageMax = 36.0m },
            new LinearRegulator { Id = 2, RegulatorName = "LM337", OutputVoltage = 1.25m, MaxOutputCurrent = 1.5m, DropoutVoltage = 2.0m, InputVoltageMin = 3.0m, InputVoltageMax = 36.0m },
            new LinearRegulator { Id = 3, RegulatorName = "LM7805", OutputVoltage = 5.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 7.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 4, RegulatorName = "LM7809", OutputVoltage = 9.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 11.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 5, RegulatorName = "LM7812", OutputVoltage = 12.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 14.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 6, RegulatorName = "LM1117-3.3", OutputVoltage = 3.3m, MaxOutputCurrent = 0.8m, DropoutVoltage = 1.2m, InputVoltageMin = 4.5m, InputVoltageMax = 15.0m },
            new LinearRegulator { Id = 7, RegulatorName = "LM1117-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 0.8m, DropoutVoltage = 1.2m, InputVoltageMin = 6.5m, InputVoltageMax = 15.0m },
            new LinearRegulator { Id = 8, RegulatorName = "LD1117-3.3", OutputVoltage = 3.3m, MaxOutputCurrent = 0.8m, DropoutVoltage = 1.1m, InputVoltageMin = 4.4m, InputVoltageMax = 15.0m },
            new LinearRegulator { Id = 9, RegulatorName = "LD1117-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 0.8m, DropoutVoltage = 1.1m, InputVoltageMin = 6.1m, InputVoltageMax = 15.0m },
            new LinearRegulator { Id = 10, RegulatorName = "LT1086-3.3", OutputVoltage = 3.3m, MaxOutputCurrent = 1.5m, DropoutVoltage = 1.5m, InputVoltageMin = 4.8m, InputVoltageMax = 25.0m },
            new LinearRegulator { Id = 11, RegulatorName = "LT1086-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 1.5m, DropoutVoltage = 1.5m, InputVoltageMin = 6.5m, InputVoltageMax = 25.0m },
            new LinearRegulator { Id = 12, RegulatorName = "LT1086-12", OutputVoltage = 12.0m, MaxOutputCurrent = 1.5m, DropoutVoltage = 1.5m, InputVoltageMin = 13.5m, InputVoltageMax = 25.0m },
            new LinearRegulator { Id = 13, RegulatorName = "LM2940-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 0.5m, InputVoltageMin = 5.5m, InputVoltageMax = 26.0m },
            new LinearRegulator { Id = 14, RegulatorName = "LM2940-9.0", OutputVoltage = 9.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 0.5m, InputVoltageMin = 9.5m, InputVoltageMax = 26.0m },
            new LinearRegulator { Id = 15, RegulatorName = "LM2937-3.3", OutputVoltage = 3.3m, MaxOutputCurrent = 0.5m, DropoutVoltage = 0.5m, InputVoltageMin = 3.8m, InputVoltageMax = 26.0m },
            new LinearRegulator { Id = 16, RegulatorName = "LM2937-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 0.5m, DropoutVoltage = 0.5m, InputVoltageMin = 5.5m, InputVoltageMax = 26.0m },
            new LinearRegulator { Id = 17, RegulatorName = "LP2950-3.3", OutputVoltage = 3.3m, MaxOutputCurrent = 0.1m, DropoutVoltage = 0.4m, InputVoltageMin = 3.7m, InputVoltageMax = 30.0m },
            new LinearRegulator { Id = 18, RegulatorName = "LP2950-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 0.1m, DropoutVoltage = 0.4m, InputVoltageMin = 5.4m, InputVoltageMax = 30.0m },
            new LinearRegulator { Id = 19, RegulatorName = "L78L05", OutputVoltage = 5.0m, MaxOutputCurrent = 0.1m, DropoutVoltage = 1.7m, InputVoltageMin = 6.7m, InputVoltageMax = 30.0m },
            new LinearRegulator { Id = 20, RegulatorName = "L78L12", OutputVoltage = 12.0m, MaxOutputCurrent = 0.1m, DropoutVoltage = 1.7m, InputVoltageMin = 13.7m, InputVoltageMax = 30.0m },
            new LinearRegulator { Id = 21, RegulatorName = "L78M05", OutputVoltage = 5.0m, MaxOutputCurrent = 0.5m, DropoutVoltage = 2.0m, InputVoltageMin = 7.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 22, RegulatorName = "L78M12", OutputVoltage = 12.0m, MaxOutputCurrent = 0.5m, DropoutVoltage = 2.0m, InputVoltageMin = 14.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 23, RegulatorName = "L78M15", OutputVoltage = 15.0m, MaxOutputCurrent = 0.5m, DropoutVoltage = 2.0m, InputVoltageMin = 17.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 24, RegulatorName = "KA7805", OutputVoltage = 5.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 7.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 25, RegulatorName = "KA7812", OutputVoltage = 12.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 14.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 26, RegulatorName = "KA7815", OutputVoltage = 15.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 17.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 27, RegulatorName = "LD1086-3.3", OutputVoltage = 3.3m, MaxOutputCurrent = 1.5m, DropoutVoltage = 1.3m, InputVoltageMin = 4.6m, InputVoltageMax = 20.0m },
            new LinearRegulator { Id = 28, RegulatorName = "LD1086-5.0", OutputVoltage = 5.0m, MaxOutputCurrent = 1.5m, DropoutVoltage = 1.3m, InputVoltageMin = 6.3m, InputVoltageMax = 20.0m },
            new LinearRegulator { Id = 29, RegulatorName = "LD1086-12", OutputVoltage = 12.0m, MaxOutputCurrent = 1.5m, DropoutVoltage = 1.3m, InputVoltageMin = 13.3m, InputVoltageMax = 20.0m },
            new LinearRegulator { Id = 30, RegulatorName = "LM338", OutputVoltage = 1.25m, MaxOutputCurrent = 5.0m, DropoutVoltage = 2.0m, InputVoltageMin = 4.2m, InputVoltageMax = 32.0m },
            new LinearRegulator { Id = 31, RegulatorName = "TL783-12", OutputVoltage = 12.0m, MaxOutputCurrent = 0.7m, DropoutVoltage = 1.7m, InputVoltageMin = 14.0m, InputVoltageMax = 30.0m },
            new LinearRegulator { Id = 32, RegulatorName = "TL783-15", OutputVoltage = 15.0m, MaxOutputCurrent = 0.7m, DropoutVoltage = 1.7m, InputVoltageMin = 17.0m, InputVoltageMax = 30.0m },
            new LinearRegulator { Id = 33, RegulatorName = "UA7812", OutputVoltage = 12.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 14.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 34, RegulatorName = "UA7805", OutputVoltage = 5.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 7.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 35, RegulatorName = "NCP7805", OutputVoltage = 5.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 7.0m, InputVoltageMax = 35.0m },
            new LinearRegulator { Id = 36, RegulatorName = "NCP7812", OutputVoltage = 12.0m, MaxOutputCurrent = 1.0m, DropoutVoltage = 2.0m, InputVoltageMin = 14.0m, InputVoltageMax = 35.0m }
        );
    }
}
